
void FUN_180163c60(undefined8 param_1,FILE *param_2)

{
  int _FileHandle;
  
  fflush(param_2);
  _FileHandle = _fileno(param_2);
  _commit(_FileHandle);
                    /* WARNING: Could not recover jumptable at 0x000180163c8a. Too many branches */
                    /* WARNING: Treating indirect jump as call */
  fclose(param_2);
  return;
}

