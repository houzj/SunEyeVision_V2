
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1805a57a0(longlong param_1,int param_2,int param_3,int *param_4,longlong *param_5,
                  longlong *param_6)

{
  longlong *plVar1;
  undefined4 uVar2;
  longlong *plVar3;
  longlong *plVar4;
  undefined1 auStack_88 [32];
  longlong *plStack_68;
  undefined1 uStack_60;
  undefined *puStack_58;
  undefined8 uStack_50;
  undefined8 auStack_48 [3];
  ulonglong uStack_30;
  ulonglong uStack_28;
  
  uStack_50 = 0xfffffffffffffffe;
  uStack_28 = _DAT_1808559e0 ^ (ulonglong)auStack_88;
  if (*(int *)(param_1 + 0xe8) == 1) {
    plVar3 = *(longlong **)*param_5;
    if (plVar3 != (longlong *)*param_5) {
      do {
        if ((*param_4 == *(int *)((longlong)plVar3 + 0x24)) && (param_6 != plVar3 + 9)) {
          FUN_180577f30(param_6,plVar3 + 9,0,0xffffffffffffffff);
        }
        plVar3 = (longlong *)*plVar3;
      } while (plVar3 != (longlong *)*param_5);
    }
  }
  else {
    puStack_58 = &UNK_1807ea4f0;
    uVar2 = 1;
    if (param_3 - 21000U < 999) {
      uVar2 = 0x14;
      param_2 = param_3;
    }
    param_5 = (longlong *)*param_5;
    plVar3 = (longlong *)*param_5;
    if (plVar3 != param_5) {
      do {
        if (*param_4 == *(int *)((longlong)plVar3 + 0x24)) {
          plStack_68 = plVar3 + 9;
          uStack_60 = 1;
          plVar1 = (longlong *)FUN_18069cba0(&puStack_58,auStack_48,uVar2,param_2);
          plVar4 = plVar3 + 9;
          if (plVar4 != plVar1) {
            if (0xf < (ulonglong)plVar3[0xc]) {
              __3_YAXPEAX_Z(*plVar4);
            }
            plVar3[0xc] = 0xf;
            plVar3[0xb] = 0;
            *(undefined1 *)plVar4 = 0;
            FUN_180581c90(plVar4,plVar1);
          }
          if (0xf < uStack_30) {
            __3_YAXPEAX_Z(auStack_48[0]);
          }
          if (param_6 != plVar4) {
            FUN_180577f30(param_6,plVar4,0,0xffffffffffffffff);
          }
          break;
        }
        plVar3 = (longlong *)*plVar3;
      } while (plVar3 != param_5);
    }
  }
  FUN_180745b60(uStack_28 ^ (ulonglong)auStack_88);
  return;
}

