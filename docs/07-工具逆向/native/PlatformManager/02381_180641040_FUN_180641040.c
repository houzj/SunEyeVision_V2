
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_180641040(undefined8 param_1,longlong param_2)

{
  longlong lVar1;
  ulonglong uVar2;
  undefined8 uVar3;
  undefined8 uVar4;
  undefined1 auStack_98 [32];
  undefined4 uStack_78;
  undefined8 uStack_70;
  undefined2 uStack_68;
  undefined6 uStack_66;
  undefined8 uStack_58;
  ulonglong uStack_50;
  undefined8 auStack_48 [3];
  ulonglong uStack_30;
  ulonglong uStack_28;
  
  uStack_70 = 0xfffffffffffffffe;
  uStack_28 = _DAT_1808559e0 ^ (ulonglong)auStack_98;
  uStack_78 = 0;
  lVar1 = FUN_1805fb330(param_2,0x2e);
  if ((lVar1 - 1U < 0xfffffffffffffffe) && (lVar1 != *(longlong *)(param_2 + 0x10) + -1)) {
    uVar2 = FUN_1805fb330(param_2,0x5c);
    if ((uVar2 != 0xffffffffffffffff) && (lVar1 - 1U <= uVar2)) {
      uStack_50 = 7;
      uStack_58 = 0;
      uStack_68 = 0;
      FUN_180647c70(param_1,param_2,&uStack_68);
      goto code_r0x000180641182;
    }
    uVar3 = FUN_1805818d0(param_2,auStack_48,lVar1,0xffffffffffffffff);
    uVar4 = FUN_1805818d0(param_2,&uStack_68,0,lVar1);
    FUN_180647cf0(param_1,uVar4,uVar3);
    if (7 < uStack_50) {
      __3_YAXPEAX_Z(CONCAT62(uStack_66,uStack_68));
    }
    uStack_50 = 7;
    uStack_58 = 0;
    uStack_68 = 0;
    if (uStack_30 < 8) goto code_r0x000180641195;
  }
  else {
    uStack_50 = 7;
    uStack_58 = 0;
    uStack_68 = 0;
    FUN_180647c70(param_1,param_2,&uStack_68);
code_r0x000180641182:
    if (uStack_50 < 8) goto code_r0x000180641195;
    auStack_48[0] = CONCAT62(uStack_66,uStack_68);
  }
  __3_YAXPEAX_Z(auStack_48[0]);
code_r0x000180641195:
  FUN_180745b60(uStack_28 ^ (ulonglong)auStack_98);
  return;
}

