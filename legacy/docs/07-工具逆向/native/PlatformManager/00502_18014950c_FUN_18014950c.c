
undefined8 FUN_18014950c(longlong param_1,longlong *param_2,longlong *param_3)

{
  int iVar1;
  longlong lVar2;
  short *psVar3;
  int iVar4;
  
  iVar1 = func_0x0001807466fa();
  psVar3 = (short *)(param_1 + (longlong)iVar1 * 2);
  iVar4 = iVar1;
  while (0 < iVar4) {
    psVar3 = psVar3 + -1;
    iVar4 = iVar4 + -1;
    if ((*psVar3 == 0x5c) || (*psVar3 == 0x2f)) break;
  }
  if (iVar4 == 0) {
    if (param_2 != (longlong *)0x0) {
      lVar2 = func_0x000180746094(0x20a);
      *param_2 = lVar2;
      if (lVar2 == 0) {
        FUN_180149034(0xe,&UNK_1807c4840);
      }
      iVar4 = GetCurrentDirectoryW(0x104,*param_2);
      if (iVar4 == 0) {
        func_0x00018074608e(*param_2);
        *param_2 = 0;
        return 0xffffffff;
      }
    }
    lVar2 = func_0x0001807466f4(param_1);
    *param_3 = lVar2;
  }
  else {
    if (param_2 != (longlong *)0x0) {
      lVar2 = func_0x000180746094((longlong)(iVar4 + 1) * 2);
      *param_2 = lVar2;
      if (lVar2 == 0) {
        FUN_180149034(0xe,&UNK_1807c4840);
      }
      func_0x0001807466ee(*param_2,param_1,(longlong)iVar4);
      *(undefined2 *)(*param_2 + (longlong)iVar4 * 2) = 0;
    }
    lVar2 = func_0x000180746094((longlong)(iVar1 - iVar4) * 2);
    *param_3 = lVar2;
    if (lVar2 == 0) {
      FUN_180149034(0xe,&UNK_1807c4840);
    }
    func_0x0001807466ee(*param_3,param_1 + 2 + (longlong)iVar4 * 2,(longlong)((iVar1 - iVar4) + -1))
    ;
    *(undefined2 *)(*param_3 + -2 + ((longlong)iVar1 - (longlong)iVar4) * 2) = 0;
  }
  return 0;
}

