
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1805c9ec0(undefined8 param_1,undefined4 *param_2)

{
  longlong lVar1;
  longlong *plVar2;
  char cVar3;
  int iVar4;
  undefined4 uVar5;
  undefined8 uVar6;
  longlong lVar7;
  undefined2 *puVar8;
  longlong lVar9;
  longlong lVar10;
  undefined1 *puVar11;
  char *pcVar12;
  longlong lVar13;
  longlong lVar14;
  undefined1 auStack_128 [32];
  undefined4 uStack_108;
  undefined *puStack_100;
  undefined *apuStack_f8 [5];
  longlong *plStack_d0;
  longlong lStack_c0;
  longlong lStack_a0;
  undefined8 uStack_88;
  undefined1 uStack_80;
  undefined7 uStack_7f;
  undefined8 uStack_70;
  ulonglong uStack_68;
  undefined2 uStack_60;
  undefined6 uStack_5e;
  undefined8 uStack_50;
  ulonglong uStack_48;
  undefined8 auStack_40 [3];
  ulonglong uStack_28;
  ulonglong uStack_20;
  
  uStack_88 = 0xfffffffffffffffe;
  uStack_20 = _DAT_1808559e0 ^ (ulonglong)auStack_128;
  uStack_48 = 7;
  lVar14 = 0;
  uStack_50 = 0;
  uStack_60 = 0;
  iVar4 = FUN_1805c95f0(param_1,&uStack_60);
  if (iVar4 == 0) {
    uStack_68 = 0xf;
    uStack_70 = 0;
    uStack_80 = 0;
    puVar8 = &uStack_60;
    if (7 < uStack_48) {
      puVar8 = (undefined2 *)CONCAT62(uStack_5e,uStack_60);
    }
    cVar3 = FUN_18058e460(puVar8,&uStack_80);
    if (cVar3 == '\0') {
      if (0xf < uStack_68) {
        __3_YAXPEAX_Z(CONCAT71(uStack_7f,uStack_80));
      }
      uStack_80 = 0;
      uStack_70 = 0;
      uStack_68 = 0xf;
      if (7 < uStack_48) {
        __3_YAXPEAX_Z(CONCAT62(uStack_5e,uStack_60));
      }
    }
    else {
      cVar3 = FUN_18057a5b0(2);
      if (cVar3 != '\0') {
        uVar6 = FUN_18057a310();
        uStack_108 = 0x90d;
        FUN_18057a4b0(uVar6,2,&UNK_1807d31a8,&UNK_1807d3210);
      }
      FUN_1806ace60(apuStack_f8);
      puVar11 = &uStack_80;
      if (0xf < uStack_68) {
        puVar11 = (undefined1 *)CONCAT71(uStack_7f,uStack_80);
      }
      FUN_1806af160(apuStack_f8,puVar11,0,0);
      plVar2 = plStack_d0;
joined_r0x0001805ca050:
      if (plVar2 == (longlong *)0x0) {
code_r0x0001805ca76b:
        cVar3 = FUN_18057a5b0(4);
        if (cVar3 != '\0') {
          uVar6 = FUN_18057a310();
          uStack_108 = 0x91c;
          FUN_18057a4b0(uVar6,4,&UNK_1807d32d8,&UNK_1807d3210);
        }
        apuStack_f8[0] = &UNK_1807d4448;
        if (lStack_a0 != 0x180879250) {
          ___V_YAXPEAX_Z();
        }
        apuStack_f8[0] = &UNK_1807ec820;
        while (plStack_d0 != (longlong *)0x0) {
          plVar2 = (longlong *)plStack_d0[9];
          (**(code **)*plStack_d0)(plStack_d0,1);
          plStack_d0 = plVar2;
        }
        if (lStack_c0 != 0x180879250) {
          ___V_YAXPEAX_Z();
        }
      }
      else {
        lVar7 = (**(code **)(*plVar2 + 0x30))(plVar2);
        if (lVar7 == 0) goto code_r0x0001805ca064;
        lVar7 = (**(code **)(*plVar2 + 0x30))(plVar2);
        if (lVar7 == 0) goto code_r0x0001805ca76b;
        lVar7 = FUN_1806ac6c0(lVar7,&UNK_1807d3020);
        if (lVar7 == 0) {
          cVar3 = FUN_18057a5b0(4);
          if (cVar3 != '\0') {
            uVar6 = FUN_18057a310();
            uStack_108 = 0x924;
            FUN_18057a4b0(uVar6,4,&UNK_1807d32a0,&UNK_1807d3210);
          }
          apuStack_f8[0] = &UNK_1807d4448;
          if (lStack_a0 != 0x180879250) {
            ___V_YAXPEAX_Z();
          }
          apuStack_f8[0] = &UNK_1807ec820;
          while (plStack_d0 != (longlong *)0x0) {
            plVar2 = (longlong *)plStack_d0[9];
            (**(code **)*plStack_d0)(plStack_d0,1);
            plStack_d0 = plVar2;
          }
          if (lStack_c0 != 0x180879250) {
            ___V_YAXPEAX_Z();
          }
          goto code_r0x0001805ca807;
        }
        lVar7 = FUN_1806ac680(lVar7);
        if (lVar7 != 0) {
          lVar1 = lVar7 + 0x50;
          lVar13 = *(longlong *)(lVar7 + 0x88);
          goto joined_r0x0001805ca1fe;
        }
        cVar3 = FUN_18057a5b0(4);
        if (cVar3 != '\0') {
          uVar6 = FUN_18057a310();
          uStack_108 = 0x92c;
          FUN_18057a4b0(uVar6,4,&UNK_1807d3268,&UNK_1807d3210);
        }
        apuStack_f8[0] = &UNK_1807d4448;
        if (lStack_a0 != 0x180879250) {
          ___V_YAXPEAX_Z();
        }
        apuStack_f8[0] = &UNK_1807ec820;
        while (plStack_d0 != (longlong *)0x0) {
          plVar2 = (longlong *)plStack_d0[9];
          (**(code **)*plStack_d0)(plStack_d0,1);
          plStack_d0 = plVar2;
        }
        if (lStack_c0 != 0x180879250) {
          ___V_YAXPEAX_Z();
        }
      }
code_r0x0001805ca807:
      apuStack_f8[0] = &UNK_1807ec800;
      if (0xf < uStack_68) {
        __3_YAXPEAX_Z(CONCAT71(uStack_7f,uStack_80));
      }
      uStack_68 = 0xf;
      uStack_70 = 0;
      uStack_80 = 0;
      if (7 < uStack_48) {
        __3_YAXPEAX_Z(CONCAT62(uStack_5e,uStack_60));
      }
    }
  }
  else {
    cVar3 = FUN_18057a5b0(4);
    if (cVar3 != '\0') {
      uVar6 = FUN_18057a310();
      uStack_108 = 0x902;
      FUN_18057a4b0(uVar6,4,&UNK_1807d31d0,&UNK_1807d3210);
    }
    if (7 < uStack_48) {
      __3_YAXPEAX_Z(CONCAT62(uStack_5e,uStack_60));
    }
  }
  goto code_r0x0001805ca939;
code_r0x0001805ca064:
  plVar2 = (longlong *)plVar2[9];
  goto joined_r0x0001805ca050;
joined_r0x0001805ca1fe:
  if (lVar13 != lVar1) {
    iVar4 = func_0x0001807466d6(*(longlong *)(lVar13 + 0x20) + 0x10,&UNK_1807d2fb0);
    if (iVar4 != 0) goto code_r0x0001805ca224;
    if (*(longlong *)(lVar13 + 0x28) != -0x10) {
      uVar5 = atoi();
      *param_2 = uVar5;
      for (lVar13 = *(longlong *)(lVar7 + 0x88); lVar13 != lVar1;
          lVar13 = *(longlong *)(lVar13 + 0x38)) {
        lVar9 = lVar14;
        while (lVar10 = lVar9 + 1,
              *(char *)(*(longlong *)(lVar13 + 0x20) + 0x10 + lVar9) == (&UNK_1807d308c)[lVar9]) {
          lVar9 = lVar10;
          if (lVar10 == 5) {
            if (*(longlong *)(lVar13 + 0x28) == -0x10) goto code_r0x0001805ca5ac;
            uVar6 = FUN_1806ab400(auStack_40);
            FUN_1805814e0(param_2 + 2,uVar6);
            if (0xf < uStack_28) {
              __3_YAXPEAX_Z(auStack_40[0]);
            }
            lVar13 = *(longlong *)(lVar7 + 0x88);
            goto joined_r0x0001805ca2da;
          }
        }
      }
code_r0x0001805ca5ac:
      cVar3 = FUN_18057a5b0(4);
      if (cVar3 != '\0') {
        uVar6 = FUN_18057a310();
        puStack_100 = &UNK_1807d308c;
        uStack_108 = 0x93b;
        FUN_18057a4b0(uVar6,4,&UNK_1807d3230,&UNK_1807d3210);
      }
      apuStack_f8[0] = &UNK_1807d4448;
      if (lStack_a0 != 0x180879250) {
        ___V_YAXPEAX_Z();
      }
      apuStack_f8[0] = &UNK_1807ec820;
      while (plStack_d0 != (longlong *)0x0) {
        plVar2 = (longlong *)plStack_d0[9];
        (**(code **)*plStack_d0)(plStack_d0,1);
        plStack_d0 = plVar2;
      }
      if (lStack_c0 != 0x180879250) {
        ___V_YAXPEAX_Z();
      }
      goto code_r0x0001805ca707;
    }
  }
  goto code_r0x0001805ca65c;
code_r0x0001805ca224:
  lVar13 = *(longlong *)(lVar13 + 0x38);
  goto joined_r0x0001805ca1fe;
joined_r0x0001805ca2da:
  if (lVar13 == lVar1) goto code_r0x0001805ca4fc;
  iVar4 = func_0x0001807466d6(*(longlong *)(lVar13 + 0x20) + 0x10,&UNK_1807d3080);
  if (iVar4 != 0) goto code_r0x0001805ca2f4;
  pcVar12 = (char *)(*(longlong *)(lVar13 + 0x28) + 0x10);
  if (pcVar12 == (char *)0x0) goto code_r0x0001805ca4fc;
  if (*pcVar12 != '\0') {
    lVar14 = -1;
    do {
      lVar14 = lVar14 + 1;
    } while (pcVar12[lVar14] != '\0');
  }
  FUN_180577de0(param_2 + 10,pcVar12,lVar14);
  lVar14 = *(longlong *)(lVar7 + 0x88);
  do {
    if (lVar14 == lVar1) {
code_r0x0001805ca458:
      cVar3 = FUN_18057a5b0(4);
      if (cVar3 != '\0') {
        uVar6 = FUN_18057a310();
        puStack_100 = &UNK_1807d3068;
        uStack_108 = 0x94b;
        FUN_18057a4b0(uVar6,4,&UNK_1807d3230,&UNK_1807d3210);
      }
      apuStack_f8[0] = &UNK_1807d4448;
      if (lStack_a0 != 0x180879250) {
        ___V_YAXPEAX_Z();
      }
      apuStack_f8[0] = &UNK_1807ec820;
      while (plStack_d0 != (longlong *)0x0) {
        plVar2 = (longlong *)plStack_d0[9];
        (**(code **)*plStack_d0)(plStack_d0,1);
        plStack_d0 = plVar2;
      }
      if (lStack_c0 != 0x180879250) {
        ___V_YAXPEAX_Z();
      }
      goto code_r0x0001805ca707;
    }
    iVar4 = func_0x0001807466d6(*(longlong *)(lVar14 + 0x20) + 0x10,&UNK_1807d3068);
    if (iVar4 == 0) {
      if (*(longlong *)(lVar14 + 0x28) != -0x10) {
        uVar5 = atoi();
        param_2[1] = uVar5;
        apuStack_f8[0] = &UNK_1807d4448;
        if (lStack_a0 != 0x180879250) {
          ___V_YAXPEAX_Z();
        }
        apuStack_f8[0] = &UNK_1807ec820;
        while (plStack_d0 != (longlong *)0x0) {
          plVar2 = (longlong *)plStack_d0[9];
          (**(code **)*plStack_d0)(plStack_d0,1);
          plStack_d0 = plVar2;
        }
        if (lStack_c0 != 0x180879250) {
          ___V_YAXPEAX_Z();
        }
        apuStack_f8[0] = &UNK_1807ec800;
        if (0xf < uStack_68) {
          __3_YAXPEAX_Z(CONCAT71(uStack_7f,uStack_80));
        }
        uStack_68 = 0xf;
        uStack_70 = 0;
        uStack_80 = 0;
        if (7 < uStack_48) {
          __3_YAXPEAX_Z(CONCAT62(uStack_5e,uStack_60));
        }
        goto code_r0x0001805ca939;
      }
      goto code_r0x0001805ca458;
    }
    lVar14 = *(longlong *)(lVar14 + 0x38);
  } while( true );
code_r0x0001805ca2f4:
  lVar13 = *(longlong *)(lVar13 + 0x38);
  goto joined_r0x0001805ca2da;
code_r0x0001805ca65c:
  cVar3 = FUN_18057a5b0(4);
  if (cVar3 != '\0') {
    uVar6 = FUN_18057a310();
    puStack_100 = &UNK_1807d2fb0;
    uStack_108 = 0x933;
    FUN_18057a4b0(uVar6,4,&UNK_1807d3230,&UNK_1807d3210);
  }
  apuStack_f8[0] = &UNK_1807d4448;
  if (lStack_a0 != 0x180879250) {
    ___V_YAXPEAX_Z();
  }
  apuStack_f8[0] = &UNK_1807ec820;
  while (plStack_d0 != (longlong *)0x0) {
    plVar2 = (longlong *)plStack_d0[9];
    (**(code **)*plStack_d0)(plStack_d0,1);
    plStack_d0 = plVar2;
  }
  if (lStack_c0 != 0x180879250) {
    ___V_YAXPEAX_Z();
  }
  goto code_r0x0001805ca707;
code_r0x0001805ca4fc:
  cVar3 = FUN_18057a5b0(4);
  if (cVar3 != '\0') {
    uVar6 = FUN_18057a310();
    puStack_100 = &UNK_1807d3080;
    uStack_108 = 0x943;
    FUN_18057a4b0(uVar6,4,&UNK_1807d3230,&UNK_1807d3210);
  }
  apuStack_f8[0] = &UNK_1807d4448;
  if (lStack_a0 != 0x180879250) {
    ___V_YAXPEAX_Z();
  }
  apuStack_f8[0] = &UNK_1807ec820;
  while (plStack_d0 != (longlong *)0x0) {
    plVar2 = (longlong *)plStack_d0[9];
    (**(code **)*plStack_d0)(plStack_d0,1);
    plStack_d0 = plVar2;
  }
  if (lStack_c0 != 0x180879250) {
    ___V_YAXPEAX_Z();
  }
code_r0x0001805ca707:
  apuStack_f8[0] = &UNK_1807ec800;
  if (0xf < uStack_68) {
    __3_YAXPEAX_Z(CONCAT71(uStack_7f,uStack_80));
  }
  uStack_68 = 0xf;
  uStack_70 = 0;
  uStack_80 = 0;
  if (7 < uStack_48) {
    __3_YAXPEAX_Z(CONCAT62(uStack_5e,uStack_60));
  }
code_r0x0001805ca939:
  FUN_180745b60(uStack_20 ^ (ulonglong)auStack_128);
  return;
}

