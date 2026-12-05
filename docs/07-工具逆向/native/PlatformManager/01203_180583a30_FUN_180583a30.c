
void FUN_180583a30(undefined8 *param_1,ulonglong param_2)

{
  ulonglong uVar1;
  char cVar2;
  
  uVar1 = param_1[2];
  if ((uVar1 <= param_2) && (param_1[3] != param_2)) {
    cVar2 = FUN_180578080(param_1,param_2,1);
    if (cVar2 != '\0') {
      param_1[2] = uVar1;
      if (0xf < (ulonglong)param_1[3]) {
        param_1 = (undefined8 *)*param_1;
      }
      *(undefined1 *)((longlong)param_1 + uVar1) = 0;
    }
  }
  return;
}

