
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1806f6080(longlong *param_1,undefined8 param_2)

{
  char cVar1;
  undefined8 uVar2;
  undefined8 uVar3;
  undefined1 auStack_98 [32];
  undefined1 auStack_78 [8];
  undefined8 uStack_70;
  undefined8 auStack_68 [3];
  ulonglong uStack_50;
  undefined1 auStack_48 [24];
  undefined *puStack_30;
  ulonglong uStack_10;
  
  puStack_30 = &UNK_1806f6096;
  (**(code **)(*param_1 + 0x30))();
  uStack_70 = 0xfffffffffffffffe;
  uStack_10 = _DAT_1808559e0 ^ (ulonglong)auStack_98;
  cVar1 = (**(code **)(*param_1 + 0x50))(param_1,param_2);
  if ((cVar1 != '\0') && (cVar1 = (**(code **)(*param_1 + 0x38))(param_1), cVar1 == '\0')) {
    auStack_78[0] = 0;
    uVar2 = FUN_1806f5b20(auStack_68,&UNK_180769e94,param_1);
    uVar3 = func_0x0001806e5510(auStack_48,2,&UNK_180769c40);
    uVar2 = FUN_1806e5640(uVar3,uVar2);
    func_0x0001806e5630(auStack_78,uVar2);
    FUN_1806e55d0(auStack_48);
    if (0xf < uStack_50) {
      func_0x000180745cac(auStack_68[0]);
    }
  }
  FUN_180745b60(uStack_10 ^ (ulonglong)auStack_98);
  return;
}

