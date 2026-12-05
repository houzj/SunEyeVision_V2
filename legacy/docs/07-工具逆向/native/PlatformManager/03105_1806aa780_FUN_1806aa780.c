
void FUN_1806aa780(longlong *param_1)

{
  char cVar1;
  undefined8 uVar2;
  longlong *plVar3;
  
  cVar1 = FUN_18057a5b0(2);
  if (cVar1 != '\0') {
    uVar2 = FUN_18057a310();
    FUN_18057a4b0(uVar2,2,&UNK_1807ec148,&UNK_1807ec1b0,0x89,param_1[7]);
  }
  if (param_1[1] != 0) {
    CloseHandle();
  }
  param_1[1] = 0;
  if (*param_1 != -1) {
    CloseHandle();
  }
  plVar3 = param_1 + 2;
  *param_1 = -1;
  param_1[4] = 0;
  if (0xf < (ulonglong)param_1[5]) {
    plVar3 = (longlong *)*plVar3;
  }
  *(undefined1 *)plVar3 = 0;
  param_1[7] = 0;
  cVar1 = FUN_18057a5b0(2);
  if (cVar1 != '\0') {
    uVar2 = FUN_18057a310();
    FUN_18057a4b0(uVar2,2,&UNK_1807ec168,&UNK_1807ec1b0,0xa3);
  }
  return;
}

