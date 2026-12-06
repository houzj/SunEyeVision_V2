
void FUN_180006430(undefined8 param_1,char *param_2)

{
  longlong lVar1;
  
  if (*param_2 == '\0') {
    FUN_180006300(param_1,param_2,0);
    return;
  }
  lVar1 = -1;
  do {
    lVar1 = lVar1 + 1;
  } while (param_2[lVar1] != '\0');
  FUN_180006300();
  return;
}

