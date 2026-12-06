
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_18063cf50(undefined8 param_1,undefined8 param_2)

{
  undefined8 *puVar1;
  undefined8 *puVar2;
  undefined1 auStack_c8 [32];
  undefined *apuStack_a8 [2];
  longlong *plStack_98;
  undefined1 uStack_90;
  undefined7 uStack_8f;
  undefined8 uStack_80;
  ulonglong uStack_78;
  undefined2 uStack_70;
  undefined6 uStack_6e;
  undefined8 uStack_60;
  ulonglong uStack_58;
  undefined2 uStack_4c;
  undefined1 uStack_4a;
  ulonglong uStack_38;
  
  uStack_38 = _DAT_1808559e0 ^ (ulonglong)auStack_c8;
  apuStack_a8[0] = &UNK_1807e4998;
  plStack_98 = (longlong *)__Init_locale_std__CAPEAV_Locimp_12__N_Z(1);
  puVar2 = (undefined8 *)0x0;
  uStack_78 = 0xf;
  uStack_58 = 7;
  uStack_80 = 0;
  uStack_90 = 0;
  uStack_60 = 0;
  uStack_70 = 0;
  uStack_4c = 0;
  uStack_4a = 0;
  puVar1 = (undefined8 *)__2_YAPEAX_K_Z(0x40);
  if (puVar1 != (undefined8 *)0x0) {
    __0__codecvt__WDH_std__QEAA__K_Z(puVar1,0);
    *puVar1 = &UNK_1807e4510;
    puVar2 = puVar1;
  }
  FUN_180645ce0(apuStack_a8,puVar2);
  FUN_180644fc0(apuStack_a8,param_1,param_2);
  apuStack_a8[0] = &UNK_1807e4998;
  if (7 < uStack_58) {
    __3_YAXPEAX_Z(CONCAT62(uStack_6e,uStack_70));
  }
  uStack_58 = 7;
  uStack_60 = 0;
  uStack_70 = 0;
  if (0xf < uStack_78) {
    __3_YAXPEAX_Z(CONCAT71(uStack_8f,uStack_90));
  }
  uStack_78 = 0xf;
  uStack_80 = 0;
  uStack_90 = 0;
  if ((plStack_98 != (longlong *)0x0) &&
     (puVar2 = (undefined8 *)(**(code **)(*plStack_98 + 0x10))(), puVar2 != (undefined8 *)0x0)) {
    (**(code **)*puVar2)(puVar2,1);
  }
  FUN_180745b60(uStack_38 ^ (ulonglong)auStack_c8);
  return;
}

