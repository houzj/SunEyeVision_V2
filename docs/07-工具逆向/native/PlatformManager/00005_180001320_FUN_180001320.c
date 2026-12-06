
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

longlong FUN_180001320(longlong param_1)

{
  double dVar1;
  longlong lVar2;
  undefined *puVar3;
  double dVar4;
  double dVar5;
  
  dVar1 = *(double *)(param_1 + 0x30);
  dVar4 = (double)func_0x0001807466a0((double)*(int *)(param_1 + 0x28) - dVar1);
  dVar5 = _UNK_180776658;
  if (((dVar4 <= _UNK_180776658) && (dVar1 <= _UNK_180776650)) && (_UNK_180776648 <= dVar1)) {
    lVar2 = (*pcRam00000001808521f8)(0x15);
    if (lVar2 == 0) {
      return 0;
    }
    func_0x000180746616(lVar2,&UNK_180776640,*(undefined4 *)(param_1 + 0x28));
    return lVar2;
  }
  lVar2 = (*pcRam00000001808521f8)(0x40);
  if (lVar2 == 0) {
    return 0;
  }
  dVar4 = (double)func_0x00018074669a(dVar1);
  dVar4 = (double)func_0x0001807466a0(dVar4 - dVar1);
  if ((dVar5 < dVar4) || (dVar5 = (double)func_0x0001807466a0(dVar1), _UNK_180776638 <= dVar5)) {
    dVar5 = (double)func_0x0001807466a0(dVar1);
    if (_UNK_180776628 <= dVar5) {
      dVar5 = (double)func_0x0001807466a0(dVar1);
      puVar3 = &UNK_180776620;
      if (dVar5 <= _UNK_180776618) goto code_r0x00018000142a;
    }
    puVar3 = &UNK_180776610;
  }
  else {
    puVar3 = &UNK_180776630;
  }
code_r0x00018000142a:
  func_0x000180746616(lVar2,puVar3,dVar1);
  return lVar2;
}

