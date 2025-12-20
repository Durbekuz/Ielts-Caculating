
﻿using ieltsCaculate.Doman.Models;

namespace IeltsScore.Application.Services
{
	public class IeltsCalculator
	{
		public double CalculateFinalBand(ieltsResult result)
		{
			double avg = (result.Listening +
						  result.Reading +
						  result.Writing +
						  result.Speaking) / 4;


			return Math.Round(avg * 2) / 2;
		}

		public string GetLevel(double band)
		{
			return band switch
			{
				>= 9.0 => "Expert",
				>= 8.0 => "Very Good",
				>= 7.0 => "Good ",
				>= 6.0 => "Competent",
				>= 5.0 => "Modest",

			};
		}
	}
}