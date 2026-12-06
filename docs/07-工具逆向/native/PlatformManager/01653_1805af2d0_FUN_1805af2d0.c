
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1805af2d0(undefined8 param_1,longlong *param_2)

{
  longlong *plVar1;
  code *pcVar2;
  longlong *plVar3;
  longlong *plVar4;
  longlong lVar5;
  longlong *plVar6;
  longlong lVar7;
  undefined1 auStack_a8 [32];
  undefined4 uStack_88;
  longlong *plStack_78;
  longlong lStack_70;
  longlong *plStack_68;
  undefined8 uStack_60;
  undefined8 uStack_58;
  undefined *puStack_50;
  undefined8 uStack_48;
  ulonglong uStack_30;
  ulonglong uStack_28;
  
  uStack_58 = 0xfffffffffffffffe;
  uStack_28 = _DAT_1808559e0 ^ (ulonglong)auStack_a8;
  lVar7 = 0;
  uStack_60 = 0;
  plStack_68 = (longlong *)FUN_1805a1a20(param_1,0,0);
  if ((uRam000000018087957c & 1) == 0) {
    uRam000000018087957c = uRam000000018087957c | 1;
    FUN_1805d2e40();
    FUN_180745c88(&UNK_18075ec30);
  }
  FUN_18069b240(0x1808f6a10,&plStack_68);
  lStack_70 = 0;
  plVar4 = (longlong *)FUN_1805a1950(&plStack_78,0,0);
  plVar3 = plStack_68;
  plStack_78 = plVar4;
  for (plVar6 = (longlong *)*plStack_68; plVar6 != plVar3; plVar6 = (longlong *)*plVar6) {
    lVar5 = FUN_1805a2d50(&plStack_78,plVar4,plVar4[1],plVar6 + 9);
    if (lVar7 == 0x555555555555554) {
      __Xlength_error_std__YAXPEBD_Z(&UNK_1807cd518);
      pcVar2 = (code *)swi(3);
      (*pcVar2)();
      return;
    }
    lVar7 = lVar7 + 1;
    plVar4[1] = lVar5;
    **(longlong **)(lVar5 + 8) = lVar5;
    lStack_70 = lVar7;
  }
  puStack_50 = &UNK_1807ea4f0;
  plVar6 = *(longlong **)*param_2;
  if (plVar6 != (longlong *)*param_2) {
    do {
      uStack_88 = 0x40;
      plVar4 = (longlong *)FUN_18069c060();
      plVar1 = plVar6 + 9;
      if (plVar1 != plVar4) {
        if (0xf < (ulonglong)plVar6[0xc]) {
          __3_YAXPEAX_Z(*plVar1);
        }
        plVar6[0xc] = 0xf;
        plVar6[0xb] = 0;
        *(undefined1 *)plVar1 = 0;
        if ((ulonglong)plVar4[3] < 0x10) {
          if (plVar4[2] != -1) {
            memmove(plVar1,plVar4);
          }
        }
        else {
          *plVar1 = *plVar4;
          *plVar4 = 0;
        }
        plVar6[0xb] = plVar4[2];
        plVar6[0xc] = plVar4[3];
        plVar4[3] = 0xf;
        plVar4[2] = 0;
        *(undefined1 *)plVar4 = 0;
      }
      if (0xf < uStack_30) {
        __3_YAXPEAX_Z(uStack_48);
      }
      plVar4 = plStack_78;
      lVar7 = FUN_1805a2d50(&plStack_78,plStack_78,plStack_78[1],plVar1);
      if (lStack_70 == 0x555555555555554) {
        __Xlength_error_std__YAXPEBD_Z(&UNK_1807cd518);
        break;
      }
      lStack_70 = lStack_70 + 1;
      plVar4[1] = lVar7;
      **(longlong **)(lVar7 + 8) = lVar7;
      plVar6 = (longlong *)*plVar6;
    } while (plVar6 != (longlong *)*param_2);
  }
  plVar6 = (longlong *)*plVar4;
  *plVar4 = (longlong)plVar4;
  plVar4[1] = (longlong)plVar4;
  while (plVar6 != plVar4) {
    plVar1 = (longlong *)*plVar6;
    if (0xf < (ulonglong)plVar6[5]) {
      __3_YAXPEAX_Z(plVar6[2]);
    }
    plVar6[5] = 0xf;
    plVar6[4] = 0;
    *(undefined1 *)(plVar6 + 2) = 0;
    __3_YAXPEAX_Z(plVar6);
    plVar6 = plVar1;
  }
  __3_YAXPEAX_Z(plVar4);
  plVar6 = (longlong *)*plVar3;
  *plVar3 = (longlong)plVar3;
  plVar3[1] = (longlong)plVar3;
  while (plVar6 != plVar3) {
    plVar4 = (longlong *)*plVar6;
    FUN_18059dba0(plVar6 + 2);
    __3_YAXPEAX_Z(plVar6);
    plVar6 = plVar4;
  }
  __3_YAXPEAX_Z(plVar3);
  FUN_180745b60(uStack_28 ^ (ulonglong)auStack_a8);
  return;
}

