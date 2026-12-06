
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1806e5800(int *param_1)

{
  int iVar1;
  undefined8 uVar2;
  bool bVar3;
  code *pcVar4;
  undefined8 *puVar5;
  undefined1 auStack_a8 [32];
  undefined *puStack_88;
  code *pcStack_80;
  undefined1 uStack_78;
  undefined8 uStack_70;
  undefined *apuStack_68 [3];
  undefined8 uStack_50;
  int iStack_48;
  undefined1 auStack_40 [16];
  undefined8 uStack_30;
  undefined8 uStack_28;
  ulonglong uStack_18;
  
  uStack_70 = 0xfffffffffffffffe;
  uStack_18 = _DAT_1808559e0 ^ (ulonglong)auStack_a8;
  if (*param_1 != 3) {
    if (lRam000000018085cdf0 != 2) {
      puStack_88 = &UNK_180761e68;
      pcStack_80 = FUN_1806e5950;
      uStack_78 = 0;
      FUN_1806c0250(0x18085cdf0,&puStack_88);
      puStack_88 = &UNK_180761e50;
    }
    puVar5 = puRam000000018085cde8;
    EnterCriticalSection(*puRam000000018085cde8);
    bVar3 = 0 < iRam000000018085cde0;
    LeaveCriticalSection(*puVar5);
    if (bVar3) goto code_r0x0001806e58b9;
  }
  (*_DAT_180852000)(*param_1,*(undefined8 *)(param_1 + 2),param_1[4],param_1 + 6);
code_r0x0001806e58b9:
  if (*param_1 == 3) {
    iVar1 = param_1[4];
    uVar2 = *(undefined8 *)(param_1 + 2);
    __0exception_std__QEAA_XZ(apuStack_68);
    apuStack_68[0] = &UNK_180767b50;
    uStack_28 = 0xf;
    uStack_30 = 0;
    auStack_40[0] = 0;
    uStack_50 = uVar2;
    iStack_48 = iVar1;
    FUN_180577f30(auStack_40,param_1 + 6,0,0xffffffffffffffff);
    func_0x0001807464e2(apuStack_68,&UNK_18084e050);
    pcVar4 = (code *)swi(3);
    (*pcVar4)();
    return;
  }
  FUN_180745b60(uStack_18 ^ (ulonglong)auStack_a8);
  return;
}

