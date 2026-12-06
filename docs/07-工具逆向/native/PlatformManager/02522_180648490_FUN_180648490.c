
longlong * FUN_180648490(longlong *param_1,undefined8 param_2,undefined8 param_3,undefined8 param_4)

{
  code *pcVar1;
  ulonglong uVar2;
  longlong lVar3;
  longlong *plVar4;
  longlong *plVar5;
  undefined1 auStackX_8 [8];
  longlong *plStackX_10;
  undefined1 auStack_30 [24];
  
  __0_Lockit_std__QEAA_H_Z(auStackX_8,0,param_3,param_4,0xfffffffffffffffe);
  plVar4 = plRam00000001808793d0;
  plStackX_10 = plRam00000001808793d0;
  uVar2 = __Bid_locale_std__QEAA_KXZ(_id___numpunct__W_std__2V0locale_2_A_exref);
  lVar3 = *param_1;
  if (uVar2 < *(ulonglong *)(lVar3 + 0x18)) {
    plVar5 = *(longlong **)(*(longlong *)(lVar3 + 0x10) + uVar2 * 8);
    if (plVar5 != (longlong *)0x0) goto code_r0x000180648570;
  }
  else {
    plVar5 = (longlong *)0x0;
  }
  if (*(char *)(lVar3 + 0x24) == '\0') {
code_r0x00018064850c:
    if (plVar5 != (longlong *)0x0) goto code_r0x000180648570;
  }
  else {
    lVar3 = __Getgloballocale_locale_std__CAPEAV_Locimp_12_XZ();
    if (uVar2 < *(ulonglong *)(lVar3 + 0x18)) {
      plVar5 = *(longlong **)(*(longlong *)(lVar3 + 0x10) + uVar2 * 8);
      goto code_r0x00018064850c;
    }
  }
  plVar5 = plVar4;
  if (plVar4 == (longlong *)0x0) {
    lVar3 = FUN_180648810(&plStackX_10,param_1);
    plVar5 = plStackX_10;
    if (lVar3 == -1) {
      __0bad_cast_std__QEAA_PEBD_Z(auStack_30,&UNK_1807c9fc8);
      func_0x0001807464e2(auStack_30,&UNK_18084e0b0);
      pcVar1 = (code *)swi(3);
      plVar4 = (longlong *)(*pcVar1)();
      return plVar4;
    }
    plRam00000001808793d0 = plStackX_10;
    (**(code **)(*plStackX_10 + 8))(plStackX_10);
    FUN_180745afc(plVar5);
  }
code_r0x000180648570:
  __1_Lockit_std__QEAA_XZ(auStackX_8);
  return plVar5;
}

