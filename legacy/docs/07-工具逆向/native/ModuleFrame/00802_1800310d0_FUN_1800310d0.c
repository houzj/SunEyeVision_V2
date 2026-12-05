
void FUN_1800310d0(longlong *param_1,ulonglong param_2,char *param_3)

{
  char *pcVar1;
  char *pcVar2;
  
  pcVar1 = (char *)param_1[1];
  pcVar2 = (char *)*param_1;
  if (param_2 < (ulonglong)((longlong)pcVar1 - (longlong)pcVar2)) {
    param_1[1] = (longlong)(pcVar2 + param_2);
  }
  else if ((ulonglong)((longlong)pcVar1 - (longlong)pcVar2) < param_2) {
    if ((param_3 < pcVar1) && (pcVar2 <= param_3)) {
      FUN_180034a00(param_1,pcVar2 + (param_2 - (longlong)pcVar1));
      param_3 = param_3 + (*param_1 - (longlong)pcVar2);
    }
    else {
      FUN_180034a00(param_1,pcVar2 + (param_2 - (longlong)pcVar1));
    }
    memset((void *)param_1[1],(int)*param_3,(*param_1 - param_1[1]) + param_2);
    param_1[1] = *param_1 + param_2;
  }
  return;
}

