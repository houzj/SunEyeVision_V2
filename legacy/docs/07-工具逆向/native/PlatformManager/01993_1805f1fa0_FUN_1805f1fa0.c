
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1805f1fa0(undefined8 param_1,longlong *param_2,undefined8 param_3,longlong *param_4)

{
  longlong lVar1;
  char cVar2;
  int iVar3;
  undefined8 uVar4;
  longlong lVar5;
  longlong *plVar6;
  undefined1 *puVar7;
  longlong *plVar8;
  undefined1 auStack_e8 [32];
  undefined4 uStack_c8;
  undefined4 uStack_c0;
  longlong *plStack_b8;
  undefined *puStack_b0;
  undefined1 *puStack_a8;
  undefined8 uStack_98;
  undefined1 uStack_90;
  undefined7 uStack_8f;
  longlong lStack_80;
  ulonglong uStack_78;
  undefined4 uStack_70;
  undefined4 uStack_6c;
  undefined1 uStack_68;
  undefined7 uStack_67;
  undefined8 uStack_58;
  ulonglong uStack_50;
  ulonglong uStack_48;
  
  uStack_98 = 0xfffffffffffffffe;
  uStack_48 = _DAT_1808559e0 ^ (ulonglong)auStack_e8;
  uStack_50 = 0xf;
  uStack_58 = 0;
  uStack_68 = 0;
  uStack_70 = 0xffffffff;
  uStack_6c = 0;
  FUN_180577de0(&uStack_68,&UNK_1807c90ad,0);
  plVar6 = *(longlong **)*param_2;
  if (plVar6 != (longlong *)*param_2) {
    do {
      if ((int)plVar6[2] == 6) {
        uStack_78 = 0xf;
        lStack_80 = 0;
        uStack_90 = 0;
        FUN_180577de0(&uStack_90,&UNK_1807c90ad,0);
        iVar3 = FUN_1805e1820(param_1,*(undefined4 *)((longlong)plVar6 + 0x24),&UNK_1807cf4f8,
                              &uStack_90);
        if (iVar3 == 0) {
          cVar2 = FUN_18057a5b0(2);
          if (cVar2 != '\0') {
            puVar7 = &uStack_90;
            if (0xf < uStack_78) {
              puVar7 = (undefined1 *)CONCAT71(uStack_8f,uStack_90);
            }
            plVar8 = plVar6 + 9;
            if (0xf < (ulonglong)plVar6[0xc]) {
              plVar8 = (longlong *)*plVar8;
            }
            uVar4 = FUN_18057a310();
            puStack_b0 = &UNK_1807cf4f8;
            uStack_c0 = *(undefined4 *)((longlong)plVar6 + 0x24);
            uStack_c8 = 0x2283;
            plStack_b8 = plVar8;
            puStack_a8 = puVar7;
            FUN_18057a4b0(uVar4,2,&UNK_1807db650,&UNK_1807db558);
          }
          if (lStack_80 != 0) {
            FUN_180577f30(&uStack_68,&uStack_90,0,0xffffffffffffffff);
            uStack_70 = *(undefined4 *)((longlong)plVar6 + 0x24);
            uStack_6c = (undefined4)plVar6[2];
            lVar1 = *param_4;
            lVar5 = FUN_1805a9d20();
            if (param_4[1] == 0x492492492492491) {
              __Xlength_error_std__YAXPEBD_Z(&UNK_1807cd518);
              break;
            }
            param_4[1] = param_4[1] + 1;
            *(longlong *)(lVar1 + 8) = lVar5;
            **(longlong **)(lVar5 + 8) = lVar5;
          }
        }
        else {
          cVar2 = FUN_18057a5b0(4);
          if (cVar2 != '\0') {
            plVar8 = plVar6 + 9;
            if (0xf < (ulonglong)plVar6[0xc]) {
              plVar8 = (longlong *)*plVar8;
            }
            uVar4 = FUN_18057a310();
            puStack_a8 = (undefined1 *)CONCAT44(puStack_a8._4_4_,iVar3);
            puStack_b0 = &UNK_1807cf4f8;
            uStack_c0 = *(undefined4 *)((longlong)plVar6 + 0x24);
            uStack_c8 = 0x2280;
            plStack_b8 = plVar8;
            FUN_18057a4b0(uVar4,4,&UNK_1807db520,&UNK_1807db558);
          }
        }
        if (0xf < uStack_78) {
          __3_YAXPEAX_Z(CONCAT71(uStack_8f,uStack_90));
        }
      }
      plVar6 = (longlong *)*plVar6;
    } while (plVar6 != (longlong *)*param_2);
  }
  if (0xf < uStack_50) {
    __3_YAXPEAX_Z(CONCAT71(uStack_67,uStack_68));
  }
  FUN_180745b60(uStack_48 ^ (ulonglong)auStack_e8);
  return;
}

