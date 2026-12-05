
undefined8 * FUN_180648590(undefined8 *param_1,undefined8 *param_2)

{
  int iVar1;
  longlong lVar2;
  undefined8 uVar3;
  code *pcVar4;
  undefined8 *puVar5;
  bool bVar6;
  undefined *apuStack_28 [4];
  
  *param_1 = 0;
  param_1[1] = 0;
  lVar2 = param_2[1];
  uVar3 = *param_2;
  if (lVar2 != 0) {
    iVar1 = *(int *)(lVar2 + 8);
    while (iVar1 != 0) {
      LOCK();
      bVar6 = iVar1 == *(int *)(lVar2 + 8);
      if (bVar6) {
        *(int *)(lVar2 + 8) = iVar1 + 1;
      }
      UNLOCK();
      if (bVar6) {
        FUN_180583d90(param_1,uVar3);
        return param_1;
      }
      iVar1 = *(int *)(lVar2 + 8);
    }
  }
  __0exception_std__QEAA_XZ(apuStack_28);
  apuStack_28[0] = &UNK_1807e45f0;
  func_0x0001807464e2(apuStack_28,&UNK_18084e3e0);
  pcVar4 = (code *)swi(3);
  puVar5 = (undefined8 *)(*pcVar4)();
  return puVar5;
}

