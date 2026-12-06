
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1805a5f90(longlong param_1,undefined4 param_2,undefined8 param_3,int *param_4,
                  longlong *param_5,longlong *param_6)

{
  char cVar1;
  undefined8 uVar2;
  longlong *plVar3;
  longlong *plVar4;
  longlong *plVar5;
  undefined1 auStack_78 [32];
  longlong *plStack_58;
  undefined1 uStack_50;
  undefined *puStack_48;
  undefined8 uStack_40;
  undefined8 auStack_38 [3];
  ulonglong uStack_20;
  ulonglong uStack_18;
  
  uStack_40 = 0xfffffffffffffffe;
  uStack_18 = _DAT_1808559e0 ^ (ulonglong)auStack_78;
  if (*(int *)(param_1 + 0xe8) == 1) {
    cVar1 = FUN_18057a5b0(4);
    if (cVar1 != '\0') {
      uVar2 = FUN_18057a310();
      plStack_58 = (longlong *)CONCAT44(plStack_58._4_4_,0x46);
      FUN_18057a4b0(uVar2,4,&UNK_1807cd9c8,&UNK_1807cd928);
    }
  }
  else {
    puStack_48 = &UNK_1807ea270;
    param_5 = (longlong *)*param_5;
    plVar4 = (longlong *)*param_5;
    if (plVar4 != param_5) {
      do {
        if (*param_4 == *(int *)((longlong)plVar4 + 0x24)) {
          plStack_58 = plVar4 + 9;
          uStack_50 = 1;
          plVar3 = (longlong *)FUN_18069cba0(&puStack_48,auStack_38,1,param_2);
          plVar5 = plVar4 + 9;
          if (plVar5 != plVar3) {
            if (0xf < (ulonglong)plVar4[0xc]) {
              __3_YAXPEAX_Z(*plVar5);
            }
            plVar4[0xc] = 0xf;
            plVar4[0xb] = 0;
            *(undefined1 *)plVar5 = 0;
            FUN_180581c90(plVar5,plVar3);
          }
          if (0xf < uStack_20) {
            __3_YAXPEAX_Z(auStack_38[0]);
          }
          if (param_6 != plVar5) {
            FUN_180577f30(param_6,plVar5,0,0xffffffffffffffff);
          }
          break;
        }
        plVar4 = (longlong *)*plVar4;
      } while (plVar4 != param_5);
    }
  }
  FUN_180745b60(uStack_18 ^ (ulonglong)auStack_78);
  return;
}

