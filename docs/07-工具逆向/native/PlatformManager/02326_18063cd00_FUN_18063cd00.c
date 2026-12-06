
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_18063cd00(longlong param_1)

{
  undefined4 uVar1;
  longlong lVar2;
  undefined4 *puVar3;
  undefined1 auStack_d8 [32];
  undefined8 uStack_b8;
  undefined1 *puStack_b0;
  undefined1 uStack_a8;
  undefined7 uStack_a7;
  longlong lStack_98;
  ulonglong uStack_90;
  undefined *apuStack_88 [3];
  undefined1 auStack_70 [16];
  undefined8 uStack_60;
  undefined8 uStack_58;
  undefined *apuStack_50 [3];
  undefined1 auStack_38 [32];
  ulonglong uStack_18;
  
  uStack_b8 = 0xfffffffffffffffe;
  uStack_18 = _DAT_1808559e0 ^ (ulonglong)auStack_d8;
  if (param_1 == 0) {
    uStack_90 = 0xf;
    uStack_a8 = 0;
    lStack_98 = param_1;
    FUN_180577de0(&uStack_a8,&UNK_1807e3da0,0x24);
    puStack_b0 = &uStack_a8;
    __0exception_std__QEAA_XZ(apuStack_50);
    apuStack_50[0] = &UNK_1807e4a18;
    FUN_180581460(auStack_38,&uStack_a8);
    if (0xf < uStack_90) {
      __3_YAXPEAX_Z(CONCAT71(uStack_a7,uStack_a8));
    }
    uStack_90 = 0xf;
    lStack_98 = 0;
    uStack_a8 = 0;
    __0exception_std__QEAA_AEBV01__Z(apuStack_88,apuStack_50);
    apuStack_88[0] = &UNK_1807e4a18;
    uStack_58 = 0xf;
    uStack_60 = 0;
    auStack_70[0] = 0;
    FUN_180577f30(auStack_70,auStack_38,0,0xffffffffffffffff);
    func_0x0001807464e2(apuStack_88,&UNK_18084e428);
  }
  uVar1 = _fileno();
  lVar2 = _filelengthi64(uVar1);
  if (lVar2 < 0) {
    uStack_90 = 0xf;
    lStack_98 = 0;
    uStack_a8 = 0;
    FUN_180577de0(&uStack_a8,&UNK_1807e3dc8,0x20);
    puVar3 = (undefined4 *)_errno();
    FUN_18063ca70(apuStack_50,&uStack_a8,*puVar3);
    func_0x0001807464e2(apuStack_50,&UNK_18084e428);
  }
  FUN_180745b60(uStack_18 ^ (ulonglong)auStack_d8);
  return;
}

