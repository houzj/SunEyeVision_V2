
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

double FUN_18058c620(void)

{
  longlong lStackX_8;
  longlong alStackX_10 [3];
  
  QueryPerformanceCounter(&lStackX_8);
  QueryPerformanceFrequency(alStackX_10);
  return ((double)lStackX_8 / (double)alStackX_10[0]) * _UNK_1807ee850;
}

