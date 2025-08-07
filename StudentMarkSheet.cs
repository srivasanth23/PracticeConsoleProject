namespace PracticeConsoleProject
{
    internal class StudentMarkSheet
    {
        public StudentMarkSheet() { }

        public int TotalMarks(int[] arr)
        {
            int sumition = 0;
            for (int i = 0; i < arr.Length; i++)
            {
                sumition += arr[i];
            }

            return sumition;
        }

        public int AverageMarks(int[] arr)
        {
            int marks = TotalMarks(arr);

            return marks/2;
        }
    }
}
