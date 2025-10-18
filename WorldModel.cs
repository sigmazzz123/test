using System;
using System.Media;
using System.Windows.Forms;

namespace GravityBalls
{
	public class WorldModel
	{
		public double BallX;
		public double BallY;
		public double BallRadius;
		public double WorldWidth;
		public double WorldHeight;
		public double BallVx = 250; //скорость по х
		public double BallVy = 250; // скорость по у

		public double Resistance = 0.2;
		public double Gravity = 500;
		public double Force = 30000;

		//параметры игрока
		public double PlayerX;//координаты ракетки игрока
		public double PlayerY;
		public double PlayerHeight = 80; //размеры
		public double PlayerWidth = 20;
		public double PlayerSpeed = 10;//скорость
		public int PlayerScore = 0;//кол-во очков

        //параметры игрока
        public double EnemyX;//координаты ракетки игрока
        public double EnemyY;
        public double EnemyHeight = 80; //размеры
        public double EnemyWidth = 20;
        public double EnemySpeed = 10;//скорость
        public int EnemyScore = 0;//кол-во очков


        public void SimulateTimeframe(double dt)
		{
            MoveBall(dt);
			ApplyWallsBounching();
            MoveEnemy(dt);
            ApplyPlayerBouncing(dt);
			ApplyEnemyBouncing(dt);
			ApplyPoint();
        }

		private void ApplyPoint()
		{
			if (BallX - BallRadius == 0)
			{
				PlayerScore++;
			}
            if (BallX + BallRadius == WorldWidth)
            {
                EnemyScore++;
            }
        }

		private void ApplyPlayerBouncing(double dt)
		{
			if ((BallX + BallRadius >= PlayerX)
				&& (BallY + BallRadius >= PlayerY) && (BallY - BallRadius <= PlayerY + PlayerHeight)){
				BallVx = -BallVx;
			}
		}

        private void ApplyEnemyBouncing(double dt)
        {
            if ((BallX - BallRadius <= EnemyX + EnemyWidth)
                && (BallY + BallRadius >= EnemyY) && (BallY - BallRadius <= EnemyY + EnemyHeight))
            {
                BallVx = -BallVx;
            }
        }

		private void MoveEnemy(double dt)
		{
			if(BallY < EnemyY)
			{ 
                    EnemyY -= EnemySpeed;
			}
            if (BallY > EnemyY)
            {
                EnemyY += EnemySpeed;
            }
        }

        private void MoveBall(double dt)
		{
			BallX += BallVx * dt;
			BallY += BallVy * dt;

			BallX = Math.Max(BallRadius, Math.Min(BallX, WorldWidth-BallRadius));
			BallY = Math.Max(BallRadius, Math.Min(BallY, WorldHeight-BallRadius));
        }

		private void ApplyWallsBounching()
		{
			if(BallX - BallRadius <= 0 || BallX + BallRadius >= WorldWidth)
			{
				BallVx = -BallVx;
			}

            if (BallY - BallRadius <= 0 || BallY + BallRadius >= WorldHeight)
            {
                BallVy = -BallVy;
            }

        }

		//private void ApplyAirResistance(double dt)
		//{
		//	BallVx -= Resistance * BallVx * dt;
  //          BallVy -= Resistance * BallVy * dt;
  //      }

  //      private void ApplyGravity(double dt)
  //      {
		//	BallVy += Gravity * dt;
  //      }

		//private void ApplyForce(double dt)
		//{
		//	var cursorX = Cursor.Position.X;
		//	var	cursorY = Cursor.Position.Y;
			
		//	var dx = BallX- cursorX;
		//	var dy = BallY- cursorY;

		//	var d = Math.Sqrt(dx * dx + dy * dy);

		//	var f = Force / (d * d);

		//	BallVx += dx * f * dt;
		//	BallVy += dy * f * dt;

		//}
    }
}