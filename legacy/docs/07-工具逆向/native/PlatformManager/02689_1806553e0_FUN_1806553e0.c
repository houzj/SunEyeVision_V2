
undefined8 FUN_1806553e0(longlong param_1,char *param_2,int param_3)

{
  char cVar1;
  undefined8 uVar2;
  longlong *plVar3;
  longlong lVar4;
  
  if ((param_2 == (char *)0x0) || (param_3 < 1)) {
    cVar1 = FUN_18057a5b0(4);
    if (cVar1 != '\0') {
      uVar2 = FUN_18057a310();
      FUN_18057a4b0(uVar2,4,&UNK_1807e4f20,&UNK_1807e4ef8,0x1f5);
    }
    return 0xe0000001;
  }
  cVar1 = FUN_18057a5b0(1);
  if (cVar1 != '\0') {
    plVar3 = (longlong *)(param_1 + 0x78);
    if (0xf < *(ulonglong *)(param_1 + 0x90)) {
      plVar3 = (longlong *)*plVar3;
    }
    uVar2 = FUN_18057a310();
    FUN_18057a4b0(uVar2,1,&UNK_1807e4f48,&UNK_1807e4ef8,0x1f8,plVar3,param_2);
  }
  if (*param_2 == '\0') {
    FUN_180577de0(param_1 + 0x78,param_2,0);
    return 0;
  }
  lVar4 = -1;
  do {
    lVar4 = lVar4 + 1;
  } while (param_2[lVar4] != '\0');
  FUN_180577de0(param_1 + 0x78,param_2);
  return 0;
}

