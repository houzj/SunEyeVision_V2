
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1805edea0(longlong param_1,undefined8 param_2,longlong param_3,longlong param_4,
                  longlong param_5,ulonglong param_6,longlong *param_7)

{
  longlong lVar1;
  char cVar2;
  int iVar3;
  undefined8 uVar4;
  longlong lVar5;
  undefined1 *puVar6;
  undefined1 auStack_b8 [32];
  longlong *plStack_98;
  ulonglong uStack_90;
  longlong lStack_88;
  longlong alStack_78 [2];
  undefined1 uStack_68;
  undefined7 uStack_67;
  longlong lStack_58;
  ulonglong uStack_50;
  ulonglong uStack_48;
  
  alStack_78[1] = 0xfffffffffffffffe;
  uStack_48 = _DAT_1808559e0 ^ (ulonglong)auStack_b8;
  cVar2 = FUN_18057a5b0(1);
  if (cVar2 != '\0') {
    uVar4 = FUN_18057a310();
    plStack_98 = (longlong *)CONCAT44(plStack_98._4_4_,0x1dba);
    FUN_18057a4b0(uVar4,1,&UNK_1807daaf8,&UNK_1807dab28);
  }
  if ((param_3 == 0) || (param_4 == 0)) {
    cVar2 = FUN_18057a5b0(4);
    if (cVar2 != '\0') {
      uVar4 = FUN_18057a310();
      plStack_98 = (longlong *)CONCAT44(plStack_98._4_4_,0x1dbd);
      FUN_18057a4b0(uVar4,4,&UNK_1807daa40,&UNK_1807dab28);
    }
  }
  else {
    uStack_50 = 0xf;
    lStack_58 = 0;
    uStack_68 = 0;
    FUN_180577de0(&uStack_68,&UNK_1807d8b24,3);
    lVar1 = lStack_58;
    if ((param_5 == 0) || (param_6 < 0x20)) {
      cVar2 = FUN_18057a5b0(4);
      if (cVar2 != '\0') {
        uVar4 = FUN_18057a310();
        uStack_90 = param_6;
        plStack_98 = (longlong *)CONCAT44(plStack_98._4_4_,0x1dc5);
        FUN_18057a4b0(uVar4,4,&UNK_1807daac8,&UNK_1807dab28);
      }
    }
    else {
      lVar5 = lStack_58 + param_5;
      alStack_78[0] = (param_6 - lStack_58) + -1;
      uStack_90 = 0;
      plStack_98 = alStack_78;
      iVar3 = FUN_18063c0c0(param_1 + 0x7d510,param_3,param_4,lVar5);
      if (iVar3 == 0) {
        *(undefined1 *)(alStack_78[0] + lVar5) = 0;
        puVar6 = &uStack_68;
        if (0xf < uStack_50) {
          puVar6 = (undefined1 *)CONCAT71(uStack_67,uStack_68);
        }
        func_0x000180746604(param_5,puVar6,lVar1);
        *param_7 = lVar1 + 1 + alStack_78[0];
      }
      else {
        _snprintf(param_5,param_6 - 1,&UNK_1807d7c04,iVar3);
        lVar5 = -1;
        do {
          lVar5 = lVar5 + 1;
        } while (*(char *)(param_5 + lVar5) != '\0');
        *param_7 = lVar5;
        if (iVar3 == -0x1fffffee) {
          *param_7 = alStack_78[0] + 1 + lVar1;
          cVar2 = FUN_18057a5b0(3);
          if (cVar2 != '\0') {
            uVar4 = FUN_18057a310();
            lStack_88 = *param_7;
            uStack_90 = param_6;
            plStack_98 = (longlong *)CONCAT44(plStack_98._4_4_,0x1dda);
            FUN_18057a4b0(uVar4,3,&UNK_1807daa90,&UNK_1807dab28);
          }
        }
      }
      cVar2 = FUN_18057a5b0(2);
      if (cVar2 != '\0') {
        uVar4 = FUN_18057a310();
        uStack_90 = CONCAT44(uStack_90._4_4_,iVar3);
        plStack_98 = (longlong *)CONCAT44(plStack_98._4_4_,0x1dde);
        FUN_18057a4b0(uVar4,2,&UNK_1807dac00,&UNK_1807dab28);
      }
    }
    if (0xf < uStack_50) {
      __3_YAXPEAX_Z(CONCAT71(uStack_67,uStack_68));
    }
  }
  FUN_180745b60(uStack_48 ^ (ulonglong)auStack_b8);
  return;
}

