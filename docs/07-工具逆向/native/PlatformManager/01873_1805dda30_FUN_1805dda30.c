
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1805dda30(longlong param_1,longlong *param_2)

{
  longlong lVar1;
  char cVar2;
  longlong lVar3;
  longlong *plVar4;
  longlong *plVar5;
  undefined4 uVar6;
  undefined1 *puVar7;
  longlong lVar8;
  longlong *plVar9;
  undefined1 auStack_f8 [32];
  longlong lStack_d8;
  undefined8 uStack_d0;
  undefined8 uStack_c8;
  undefined8 uStack_c0;
  undefined4 uStack_b8;
  undefined1 uStack_b0;
  undefined7 uStack_af;
  undefined8 uStack_a0;
  ulonglong uStack_98;
  undefined1 uStack_90;
  undefined7 uStack_8f;
  undefined8 uStack_80;
  ulonglong uStack_78;
  undefined8 auStack_68 [3];
  ulonglong uStack_50;
  ulonglong uStack_48;
  
  uStack_d0 = 0xfffffffffffffffe;
  uStack_48 = _DAT_1808559e0 ^ (ulonglong)auStack_f8;
  uStack_98 = 0xf;
  uStack_a0 = 0;
  uStack_b0 = 0;
  uStack_78 = 0xf;
  uStack_80 = 0;
  uStack_90 = 0;
  uStack_c8 = _UNK_1807ee870;
  uStack_c0 = _UNK_1807ee878;
  uStack_b8 = 0;
  FUN_180577de0(&uStack_b0,&UNK_1807c90ad,0);
  FUN_180577de0(&uStack_90,&UNK_1807c90ad,0);
  lVar1 = param_1 + 0x7d3c0;
  lStack_d8 = lVar1;
  if (lVar1 != 0) {
    EnterCriticalSection(lVar1);
  }
  plVar9 = (longlong *)**(longlong **)(param_1 + 0x7d3e8);
  if (plVar9 != *(longlong **)(param_1 + 0x7d3e8)) {
    do {
      if (plVar9[5] != 0) {
        uStack_c8 = CONCAT44(uStack_c8._4_4_,(int)plVar9[4]);
        puVar7 = (undefined1 *)
                 (**(code **)(*(longlong *)(plVar9[5] + 0x218) + 0x48))
                           ((longlong *)(plVar9[5] + 0x218),auStack_68);
        if (&uStack_b0 != puVar7) {
          if (0xf < uStack_98) {
            __3_YAXPEAX_Z(CONCAT71(uStack_af,uStack_b0));
          }
          uStack_98 = 0xf;
          uStack_a0 = 0;
          uStack_b0 = 0;
          FUN_180581c90(&uStack_b0,puVar7);
        }
        if (0xf < uStack_50) {
          __3_YAXPEAX_Z(auStack_68[0]);
        }
        uVar6 = (**(code **)(*(longlong *)(plVar9[5] + 0x218) + 0x28))();
        uStack_c8 = CONCAT44(uVar6,(undefined4)uStack_c8);
        uVar6 = (**(code **)(*(longlong *)(plVar9[5] + 0x218) + 0x38))();
        uStack_c0 = CONCAT44(uStack_c0._4_4_,uVar6);
        puVar7 = (undefined1 *)FUN_1806a4f90(plVar9[5],auStack_68);
        if (&uStack_90 != puVar7) {
          if (0xf < uStack_78) {
            __3_YAXPEAX_Z(CONCAT71(uStack_8f,uStack_90));
          }
          uStack_78 = 0xf;
          uStack_80 = 0;
          uStack_90 = 0;
          FUN_180581c90(&uStack_90,puVar7);
        }
        if (0xf < uStack_50) {
          __3_YAXPEAX_Z(auStack_68[0]);
        }
        uStack_c0 = CONCAT44(*(undefined4 *)(plVar9[5] + 0x2a4),(undefined4)uStack_c0);
        uStack_b8 = *(undefined4 *)(plVar9[5] + 0x2a8);
        lVar3 = *param_2;
        lVar8 = FUN_1805d2890(uStack_b8,lVar3,*(undefined8 *)(lVar3 + 8),&uStack_c8);
        if (param_2[1] == 0x276276276276275) {
          __Xlength_error_std__YAXPEBD_Z(&UNK_1807cd518);
          break;
        }
        param_2[1] = param_2[1] + 1;
        *(longlong *)(lVar3 + 8) = lVar8;
        **(longlong **)(lVar8 + 8) = lVar8;
      }
      if (*(char *)((longlong)plVar9 + 0x19) == '\0') {
        plVar4 = (longlong *)plVar9[2];
        if (*(char *)((longlong)plVar4 + 0x19) == '\0') {
          cVar2 = *(char *)(*plVar4 + 0x19);
          plVar9 = plVar4;
          plVar4 = (longlong *)*plVar4;
          while (cVar2 == '\0') {
            cVar2 = *(char *)(*plVar4 + 0x19);
            plVar9 = plVar4;
            plVar4 = (longlong *)*plVar4;
          }
        }
        else {
          cVar2 = *(char *)(plVar9[1] + 0x19);
          plVar5 = (longlong *)plVar9[1];
          plVar4 = plVar9;
          while ((plVar9 = plVar5, cVar2 == '\0' && (plVar4 == (longlong *)plVar9[2]))) {
            cVar2 = *(char *)(plVar9[1] + 0x19);
            plVar5 = (longlong *)plVar9[1];
            plVar4 = plVar9;
          }
        }
      }
    } while (plVar9 != *(longlong **)(param_1 + 0x7d3e8));
  }
  if (lVar1 != 0) {
    LeaveCriticalSection(lVar1);
  }
  if (0xf < uStack_78) {
    __3_YAXPEAX_Z(CONCAT71(uStack_8f,uStack_90));
  }
  uStack_78 = 0xf;
  uStack_80 = 0;
  uStack_90 = 0;
  if (0xf < uStack_98) {
    __3_YAXPEAX_Z(CONCAT71(uStack_af,uStack_b0));
  }
  FUN_180745b60(uStack_48 ^ (ulonglong)auStack_f8);
  return;
}

