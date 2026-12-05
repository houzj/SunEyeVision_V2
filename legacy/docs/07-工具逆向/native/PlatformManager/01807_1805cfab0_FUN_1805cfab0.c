
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1805cfab0(undefined8 param_1,undefined8 param_2,undefined4 *param_3)

{
  longlong lVar1;
  longlong *plVar2;
  char cVar3;
  int iVar4;
  undefined4 uVar5;
  undefined8 uVar6;
  longlong lVar7;
  undefined2 *puVar8;
  undefined1 *puVar9;
  longlong lVar10;
  undefined1 auStack_118 [32];
  undefined4 uStack_f8;
  undefined *puStack_f0;
  undefined *apuStack_e8 [5];
  longlong *plStack_c0;
  longlong lStack_b0;
  longlong lStack_90;
  undefined8 uStack_78;
  undefined1 uStack_70;
  undefined7 uStack_6f;
  undefined8 uStack_60;
  ulonglong uStack_58;
  undefined2 uStack_50;
  undefined6 uStack_4e;
  undefined8 uStack_40;
  ulonglong uStack_38;
  ulonglong uStack_30;
  
  uStack_78 = 0xfffffffffffffffe;
  uStack_30 = _DAT_1808559e0 ^ (ulonglong)auStack_118;
  uStack_38 = 7;
  uStack_40 = 0;
  uStack_50 = 0;
  iVar4 = FUN_1805cf2e0(param_1,&uStack_50);
  if (iVar4 == 0) {
    uStack_58 = 0xf;
    uStack_60 = 0;
    uStack_70 = 0;
    puVar8 = &uStack_50;
    if (7 < uStack_38) {
      puVar8 = (undefined2 *)CONCAT62(uStack_4e,uStack_50);
    }
    cVar3 = FUN_18058e460(puVar8,&uStack_70);
    if (cVar3 == '\0') {
      if (0xf < uStack_58) {
        __3_YAXPEAX_Z(CONCAT71(uStack_6f,uStack_70));
      }
      uStack_70 = 0;
      uStack_60 = 0;
      uStack_58 = 0xf;
      if (7 < uStack_38) {
        __3_YAXPEAX_Z(CONCAT62(uStack_4e,uStack_50));
      }
    }
    else {
      cVar3 = FUN_18057a5b0(2);
      if (cVar3 != '\0') {
        uVar6 = FUN_18057a310();
        uStack_f8 = 0x1069;
        FUN_18057a4b0(uVar6,2,&UNK_1807d3d68,&UNK_1807d3d90);
      }
      FUN_1806ace60(apuStack_e8);
      puVar9 = &uStack_70;
      if (0xf < uStack_58) {
        puVar9 = (undefined1 *)CONCAT71(uStack_6f,uStack_70);
      }
      FUN_1806af160(apuStack_e8,puVar9,0,0);
      plVar2 = plStack_c0;
joined_r0x0001805cfc3c:
      if (plVar2 == (longlong *)0x0) {
code_r0x0001805d011b:
        cVar3 = FUN_18057a5b0(4);
        if (cVar3 != '\0') {
          uVar6 = FUN_18057a310();
          uStack_f8 = 0x1078;
          FUN_18057a4b0(uVar6,4,&UNK_1807d3e58,&UNK_1807d3d90);
        }
        apuStack_e8[0] = &UNK_1807d4448;
        if (lStack_90 != 0x180879250) {
          ___V_YAXPEAX_Z();
        }
        apuStack_e8[0] = &UNK_1807ec820;
        while (plStack_c0 != (longlong *)0x0) {
          plVar2 = (longlong *)plStack_c0[9];
          (**(code **)*plStack_c0)(plStack_c0,1);
          plStack_c0 = plVar2;
        }
        if (lStack_b0 != 0x180879250) {
          ___V_YAXPEAX_Z();
        }
      }
      else {
        lVar7 = (**(code **)(*plVar2 + 0x30))(plVar2);
        if (lVar7 == 0) goto code_r0x0001805cfc50;
        lVar7 = (**(code **)(*plVar2 + 0x30))(plVar2);
        if (lVar7 == 0) goto code_r0x0001805d011b;
        lVar7 = FUN_1806ac6c0(lVar7,&UNK_1807d3cd0);
        if (lVar7 == 0) {
          cVar3 = FUN_18057a5b0(4);
          if (cVar3 != '\0') {
            uVar6 = FUN_18057a310();
            uStack_f8 = 0x1080;
            FUN_18057a4b0(uVar6,4,&UNK_1807d3e38,&UNK_1807d3d90);
          }
          apuStack_e8[0] = &UNK_1807d4448;
          if (lStack_90 != 0x180879250) {
            ___V_YAXPEAX_Z();
          }
          apuStack_e8[0] = &UNK_1807ec820;
          while (plStack_c0 != (longlong *)0x0) {
            plVar2 = (longlong *)plStack_c0[9];
            (**(code **)*plStack_c0)(plStack_c0,1);
            plStack_c0 = plVar2;
          }
          if (lStack_b0 != 0x180879250) {
            ___V_YAXPEAX_Z();
          }
          goto code_r0x0001805d01b7;
        }
        lVar7 = FUN_1806ac680(lVar7);
        if (lVar7 != 0) {
          lVar1 = lVar7 + 0x50;
          lVar10 = *(longlong *)(lVar7 + 0x88);
          if (lVar10 == lVar1) goto code_r0x0001805d000c;
          goto code_r0x0001805cfe00;
        }
        cVar3 = FUN_18057a5b0(4);
        if (cVar3 != '\0') {
          uVar6 = FUN_18057a310();
          uStack_f8 = 0x1088;
          FUN_18057a4b0(uVar6,4,&UNK_1807d3e18,&UNK_1807d3d90);
        }
        apuStack_e8[0] = &UNK_1807d4448;
        if (lStack_90 != 0x180879250) {
          ___V_YAXPEAX_Z();
        }
        apuStack_e8[0] = &UNK_1807ec820;
        while (plStack_c0 != (longlong *)0x0) {
          plVar2 = (longlong *)plStack_c0[9];
          (**(code **)*plStack_c0)(plStack_c0,1);
          plStack_c0 = plVar2;
        }
        if (lStack_b0 != 0x180879250) {
          ___V_YAXPEAX_Z();
        }
      }
code_r0x0001805d01b7:
      apuStack_e8[0] = &UNK_1807ec800;
      if (0xf < uStack_58) {
        __3_YAXPEAX_Z(CONCAT71(uStack_6f,uStack_70));
      }
      uStack_58 = 0xf;
      uStack_60 = 0;
      uStack_70 = 0;
      if (7 < uStack_38) {
        __3_YAXPEAX_Z(CONCAT62(uStack_4e,uStack_50));
      }
    }
  }
  else {
    cVar3 = FUN_18057a5b0(4);
    if (cVar3 != '\0') {
      uVar6 = FUN_18057a310();
      uStack_f8 = 0x105e;
      FUN_18057a4b0(uVar6,4,&UNK_1807d3ce8,&UNK_1807d3d90);
    }
    if (7 < uStack_38) {
      __3_YAXPEAX_Z(CONCAT62(uStack_4e,uStack_50));
    }
  }
  goto code_r0x0001805d02e8;
code_r0x0001805cfc50:
  plVar2 = (longlong *)plVar2[9];
  goto joined_r0x0001805cfc3c;
  while (lVar10 = *(longlong *)(lVar10 + 0x38), lVar10 != lVar1) {
code_r0x0001805cfe00:
    iVar4 = func_0x0001807466d6(*(longlong *)(lVar10 + 0x20) + 0x10,&UNK_1807d3c80);
    if (iVar4 == 0) {
      if (*(longlong *)(lVar10 + 0x28) != -0x10) {
        iVar4 = atoi();
        *(bool *)param_2 = iVar4 == 1;
        lVar7 = *(longlong *)(lVar7 + 0x88);
        if (lVar7 == lVar1) goto code_r0x0001805cff68;
        goto code_r0x0001805cfe60;
      }
      break;
    }
  }
code_r0x0001805d000c:
  cVar3 = FUN_18057a5b0(4);
  if (cVar3 != '\0') {
    uVar6 = FUN_18057a310();
    puStack_f0 = &UNK_1807d3c80;
    uStack_f8 = 0x108f;
    FUN_18057a4b0(uVar6,4,&UNK_1807d37b0,&UNK_1807d3d90);
  }
  apuStack_e8[0] = &UNK_1807d4448;
  if (lStack_90 != 0x180879250) {
    ___V_YAXPEAX_Z();
  }
  apuStack_e8[0] = &UNK_1807ec820;
  while (plStack_c0 != (longlong *)0x0) {
    plVar2 = (longlong *)plStack_c0[9];
    (**(code **)*plStack_c0)(plStack_c0,1);
    plStack_c0 = plVar2;
  }
  if (lStack_b0 != 0x180879250) {
    ___V_YAXPEAX_Z();
  }
  goto code_r0x0001805d00b7;
  while (lVar7 = *(longlong *)(lVar7 + 0x38), lVar7 != lVar1) {
code_r0x0001805cfe60:
    iVar4 = func_0x0001807466d6(*(longlong *)(lVar7 + 0x20) + 0x10,&UNK_1807d3d58);
    if (iVar4 == 0) {
      if (*(longlong *)(lVar7 + 0x28) != -0x10) {
        uVar5 = atoi();
        *param_3 = uVar5;
        apuStack_e8[0] = &UNK_1807d4448;
        if (lStack_90 != 0x180879250) {
          ___V_YAXPEAX_Z();
        }
        apuStack_e8[0] = &UNK_1807ec820;
        while (plStack_c0 != (longlong *)0x0) {
          plVar2 = (longlong *)plStack_c0[9];
          (**(code **)*plStack_c0)(plStack_c0,1);
          plStack_c0 = plVar2;
        }
        if (lStack_b0 != 0x180879250) {
          ___V_YAXPEAX_Z();
        }
        apuStack_e8[0] = &UNK_1807ec800;
        if (0xf < uStack_58) {
          __3_YAXPEAX_Z(CONCAT71(uStack_6f,uStack_70));
        }
        uStack_58 = 0xf;
        uStack_60 = 0;
        uStack_70 = 0;
        if (7 < uStack_38) {
          __3_YAXPEAX_Z(CONCAT62(uStack_4e,uStack_50));
        }
        goto code_r0x0001805d02e8;
      }
      break;
    }
  }
code_r0x0001805cff68:
  cVar3 = FUN_18057a5b0(4);
  if (cVar3 != '\0') {
    uVar6 = FUN_18057a310();
    puStack_f0 = &UNK_1807d3d58;
    uStack_f8 = 0x1097;
    FUN_18057a4b0(uVar6,4,&UNK_1807d37b0,&UNK_1807d3d90);
  }
  apuStack_e8[0] = &UNK_1807d4448;
  if (lStack_90 != 0x180879250) {
    ___V_YAXPEAX_Z();
  }
  apuStack_e8[0] = &UNK_1807ec820;
  while (plStack_c0 != (longlong *)0x0) {
    plVar2 = (longlong *)plStack_c0[9];
    (**(code **)*plStack_c0)(plStack_c0,1);
    plStack_c0 = plVar2;
  }
  if (lStack_b0 != 0x180879250) {
    ___V_YAXPEAX_Z();
  }
code_r0x0001805d00b7:
  apuStack_e8[0] = &UNK_1807ec800;
  if (0xf < uStack_58) {
    __3_YAXPEAX_Z(CONCAT71(uStack_6f,uStack_70));
  }
  uStack_58 = 0xf;
  uStack_60 = 0;
  uStack_70 = 0;
  if (7 < uStack_38) {
    __3_YAXPEAX_Z(CONCAT62(uStack_4e,uStack_50));
  }
code_r0x0001805d02e8:
  FUN_180745b60(uStack_30 ^ (ulonglong)auStack_118);
  return;
}

