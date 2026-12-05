
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_180648ac0(ulonglong param_1,undefined8 param_2)

{
  undefined1 *puVar1;
  undefined8 uVar2;
  undefined1 auStack_c8 [32];
  undefined1 *puStack_a8;
  undefined1 auStack_98 [8];
  undefined2 auStack_90 [4];
  ulonglong auStack_88 [2];
  undefined1 auStack_78 [48];
  undefined1 auStack_48 [48];
  ulonglong uStack_18;
  
  auStack_88[1] = 0xfffffffffffffffe;
  uStack_18 = _DAT_1808559e0 ^ (ulonglong)auStack_c8;
  auStack_88[0] = param_1;
  __Getlconv__Locinfo_std__QEBAPEBUlconv__XZ(param_2);
  __Getcvt__Locinfo_std__QEBA_AU_Cvtvec__XZ(param_2,auStack_78);
  *(undefined8 *)(param_1 + 0x10) = 0;
  *(undefined8 *)(param_1 + 0x20) = 0;
  *(undefined8 *)(param_1 + 0x28) = 0;
  __Getcvt__Locinfo_std__QEBA_AU_Cvtvec__XZ(param_2,auStack_48);
  puVar1 = (undefined1 *)func_0x000180745af4(1);
  *puVar1 = 0;
  *(undefined1 **)(param_1 + 0x10) = puVar1;
  uVar2 = __Getfalse__Locinfo_std__QEBAPEBDXZ(param_2);
  uVar2 = FUN_18063c390(uVar2);
  *(undefined8 *)(param_1 + 0x20) = uVar2;
  uVar2 = __Gettrue__Locinfo_std__QEBAPEBDXZ(param_2);
  uVar2 = FUN_18063c390(uVar2);
  *(undefined8 *)(param_1 + 0x28) = uVar2;
  auStack_98[0] = 0x2e;
  auStack_90[0] = 0;
  auStack_88[0] = auStack_88[0] & 0xffffffff00000000;
  puStack_a8 = auStack_78;
  _Mbrtowc(auStack_90,auStack_98,1,auStack_88);
  *(undefined2 *)(param_1 + 0x18) = auStack_90[0];
  auStack_98[0] = 0x2c;
  auStack_90[0] = 0;
  auStack_88[0] = auStack_88[0] & 0xffffffff00000000;
  puStack_a8 = auStack_78;
  _Mbrtowc(auStack_90,auStack_98,1,auStack_88);
  *(undefined2 *)(param_1 + 0x1a) = auStack_90[0];
  FUN_180745b60(uStack_18 ^ (ulonglong)auStack_c8);
  return;
}

