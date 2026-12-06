
bool FUN_1807354f0(undefined8 param_1,int param_2)

{
  int aiStackX_18 [4];
  
  if (cRam000000018085d1cd == '\0') {
    return true;
  }
  aiStackX_18[0] = 0;
  FUN_180735540(&UNK_180772ac0,param_1,param_2,aiStackX_18);
  return aiStackX_18[0] == param_2;
}

