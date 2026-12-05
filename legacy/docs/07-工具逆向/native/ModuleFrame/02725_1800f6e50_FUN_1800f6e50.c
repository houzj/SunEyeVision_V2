
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

int FUN_1800f6e50(longlong param_1,undefined8 param_2,int param_3,longlong *param_4,int *param_5,
                 longlong *param_6)

{
  longlong *plVar1;
  int *piVar2;
  int iVar3;
  longlong lVar4;
  ulonglong uVar5;
  ulonglong uVar6;
  char cVar7;
  int iVar8;
  uint uVar9;
  longlong lVar10;
  longlong *plVar11;
  undefined8 uVar12;
  undefined8 **ppuVar13;
  char *pcVar14;
  undefined8 *puVar15;
  char *pcVar16;
  undefined8 *puVar17;
  undefined8 *puVar18;
  undefined8 *puVar19;
  ulonglong uVar20;
  undefined1 auStack_138 [32];
  longlong local_118;
  char *local_110;
  longlong *local_108;
  char *local_100;
  longlong *local_f8;
  longlong *local_f0;
  int *local_e8;
  undefined8 *local_e0;
  undefined8 *local_d8;
  longlong local_d0;
  char *local_c8;
  undefined4 local_c0;
  undefined8 *local_b8;
  longlong local_b0;
  longlong local_a8;
  longlong *local_a0;
  undefined8 local_98;
  longlong local_90;
  longlong *local_88;
  undefined8 *local_80;
  char local_78;
  undefined7 uStack_77;
  ulonglong local_68;
  ulonglong local_60;
  ulonglong local_58;
  
  local_98 = 0xfffffffffffffffe;
  local_58 = DAT_1802a6230 ^ (ulonglong)auStack_138;
  local_e8 = param_5;
  local_f8 = param_6;
  local_c0 = 0;
  lVar4 = *(longlong *)(param_1 + 0x50);
  local_f0 = param_4;
  lVar10 = FUN_1800202d0(param_1 + 0x50);
  if ((lVar10 == *(longlong *)(param_1 + 0x50)) ||
     (iVar8 = FUN_180020a60(param_2,lVar10 + 0x20), iVar8 < 0)) {
    local_b0 = *(longlong *)(param_1 + 0x50);
    plVar11 = &local_b0;
  }
  else {
    local_d0 = lVar10;
    plVar11 = &local_d0;
  }
  if (*plVar11 == lVar4) {
    return -0x1ffffcec;
  }
  FUN_1800f7ef0(param_1,&local_a8,param_2);
  if (local_a8 == 0) {
    iVar8 = -0x1ffffffd;
    goto LAB_1800f7438;
  }
  local_60 = 0xf;
  local_68 = 0;
  local_78 = '\0';
  if (param_3 < 0) {
    iVar8 = -0x1fffffec;
LAB_1800f7410:
    pcVar14 = (char *)CONCAT71(uStack_77,local_78);
  }
  else {
    lVar4 = *(longlong *)(local_a8 + 0x10);
    if (lVar4 == 0) {
      iVar8 = -0x1ffffcec;
      goto LAB_1800f7410;
    }
    iVar3 = *(int *)(lVar4 + 0x30);
    *(int *)local_f8 = iVar3;
    if (param_3 < iVar3) {
      pcVar14 = *(char **)(*(longlong *)(lVar4 + 0x38) + 8 + (longlong)param_3 * 8);
      if (&local_78 != pcVar14) {
        FUN_180006470(&local_78,pcVar14,0,0xffffffffffffffff);
      }
    }
    else {
      iVar8 = -0x1fffffec;
      if (iVar3 == 0) {
        iVar8 = -0x1ffffcec;
      }
      if (iVar8 != 0) goto LAB_1800f7410;
    }
    uVar6 = local_68;
    piVar2 = local_e8;
    if (DAT_1802b22a0 == 1) {
      local_f8 = (longlong *)0x0;
      pcVar14 = &local_78;
      if (0xf < local_60) {
        pcVar14 = (char *)CONCAT71(uStack_77,local_78);
      }
      iVar8 = sscanf_s(pcVar14,"%d_%p");
      if ((iVar8 != 2) && (cVar7 = FUN_18001dbc0(4), cVar7 != '\0')) {
        pcVar14 = &local_78;
        if (0xf < local_60) {
          pcVar14 = (char *)CONCAT71(uStack_77,local_78);
        }
        uVar12 = FUN_18001db50();
        local_118 = CONCAT44(local_118._4_4_,0x3d7);
        local_110 = pcVar14;
        FUN_180015b40(uVar12,4,"[%s@%d] %s parse fail","CSingleModuleRst::GetPointset");
      }
      if ((*piVar2 == 0) || (local_f8 == (longlong *)0x0)) {
        cVar7 = FUN_18001dbc0(4);
        if (cVar7 != '\0') {
          pcVar14 = &local_78;
          if (0xf < local_60) {
            pcVar14 = (char *)CONCAT71(uStack_77,local_78);
          }
          uVar12 = FUN_18001db50();
          local_108 = local_f8;
          local_110 = (char *)CONCAT44(local_110._4_4_,*piVar2);
          local_118 = CONCAT44(local_118._4_4_,0x3dd);
          local_100 = pcVar14;
          FUN_180015b40(uVar12,4,
                        "[%s@%d] Parse pointsetPair fail, nDataLen=[%llu],llAddress=[%llu],pari=[%s]"
                        ,"CSingleModuleRst::GetPointset");
        }
        iVar8 = -0x1ffffffc;
      }
      else {
        *local_f0 = (longlong)local_f8;
        iVar8 = 0;
      }
      goto LAB_1800f7410;
    }
    puVar18 = *(undefined8 **)(param_1 + 0xd0);
    pcVar14 = (char *)CONCAT71(uStack_77,local_78);
    cVar7 = *(char *)((longlong)puVar18[1] + 0x19);
    plVar11 = (longlong *)(param_1 + 0xd0);
    puVar19 = puVar18;
    puVar17 = (undefined8 *)puVar18[1];
    while (local_f8 = plVar11, cVar7 == '\0') {
      puVar15 = puVar17 + 4;
      pcVar16 = &local_78;
      if (0xf < local_60) {
        pcVar16 = pcVar14;
      }
      uVar5 = puVar17[6];
      if (0xf < (ulonglong)puVar17[7]) {
        puVar15 = (undefined8 *)*puVar15;
      }
      uVar20 = uVar6;
      if (uVar5 < uVar6) {
        uVar20 = uVar5;
      }
      if (uVar20 == 0) {
        uVar9 = 0;
      }
      else {
        uVar9 = memcmp(puVar15,pcVar16,uVar20);
      }
      if (uVar9 == 0) {
        if (uVar5 < uVar6) {
          uVar9 = 0xffffffff;
        }
        else {
          uVar9 = (uint)(uVar5 != uVar6);
        }
      }
      if ((int)uVar9 < 0) {
        puVar15 = (undefined8 *)puVar17[2];
        puVar17 = puVar19;
      }
      else {
        puVar15 = (undefined8 *)*puVar17;
      }
      plVar11 = local_f8;
      puVar19 = puVar17;
      puVar17 = puVar15;
      cVar7 = *(char *)((longlong)puVar15 + 0x19);
    }
    if (puVar19 == puVar18) {
LAB_1800f719e:
      local_e0 = puVar18;
      ppuVar13 = &local_e0;
    }
    else {
      puVar17 = puVar19 + 4;
      uVar5 = puVar19[6];
      if (0xf < (ulonglong)puVar19[7]) {
        puVar17 = (undefined8 *)*puVar17;
      }
      pcVar16 = &local_78;
      if (0xf < local_60) {
        pcVar16 = pcVar14;
      }
      uVar20 = uVar5;
      if (uVar6 < uVar5) {
        uVar20 = uVar6;
      }
      if (uVar20 == 0) {
        uVar9 = 0;
      }
      else {
        uVar9 = memcmp(pcVar16,puVar17,uVar20);
      }
      if (uVar9 == 0) {
        if (uVar6 < uVar5) {
          uVar9 = 0xffffffff;
        }
        else {
          uVar9 = (uint)(uVar6 != uVar5);
        }
      }
      if ((int)uVar9 < 0) goto LAB_1800f719e;
      local_b8 = puVar19;
      ppuVar13 = &local_b8;
    }
    local_80 = *ppuVar13;
    if (local_80 == (undefined8 *)*plVar11) {
      cVar7 = FUN_18001dbc0(4);
      if (cVar7 != '\0') {
        pcVar14 = &local_78;
        if (0xf < local_60) {
          pcVar14 = (char *)CONCAT71(uStack_77,local_78);
        }
        uVar12 = FUN_18001db50();
        local_118 = CONCAT44(local_118._4_4_,1000);
        local_110 = pcVar14;
        FUN_180015b40(uVar12,4,"[%s@%d] Did not find any point set mapping info for \'%s\'",
                      "CSingleModuleRst::GetPointset");
      }
      iVar8 = -0x1fffffeb;
      goto LAB_1800f7410;
    }
    puVar18 = (undefined8 *)*plVar11;
    cVar7 = *(char *)((longlong)puVar18[1] + 0x19);
    puVar19 = puVar18;
    puVar17 = (undefined8 *)puVar18[1];
    while (cVar7 == '\0') {
      puVar15 = puVar17 + 4;
      pcVar16 = &local_78;
      if (0xf < local_60) {
        pcVar16 = pcVar14;
      }
      uVar5 = puVar17[6];
      if (0xf < (ulonglong)puVar17[7]) {
        puVar15 = (undefined8 *)*puVar15;
      }
      uVar20 = uVar6;
      if (uVar5 < uVar6) {
        uVar20 = uVar5;
      }
      if (uVar20 == 0) {
        uVar9 = 0;
      }
      else {
        uVar9 = memcmp(puVar15,pcVar16,uVar20);
      }
      if (uVar9 == 0) {
        if (uVar5 < uVar6) {
          uVar9 = 0xffffffff;
        }
        else {
          uVar9 = (uint)(uVar5 != uVar6);
        }
      }
      if ((int)uVar9 < 0) {
        puVar15 = (undefined8 *)puVar17[2];
        puVar17 = puVar19;
      }
      else {
        puVar15 = (undefined8 *)*puVar17;
      }
      puVar19 = puVar17;
      puVar17 = puVar15;
      cVar7 = *(char *)((longlong)puVar15 + 0x19);
    }
    if (puVar19 == puVar18) {
LAB_1800f72df:
      local_c8 = &local_78;
      local_118 = FUN_1800d9d40(local_f8);
      FUN_1800d9dd0(local_f8,&local_d8,puVar19,local_118 + 0x20);
      pcVar14 = (char *)CONCAT71(uStack_77,local_78);
      puVar19 = local_d8;
    }
    else {
      puVar18 = puVar19 + 4;
      uVar5 = puVar19[6];
      if (0xf < (ulonglong)puVar19[7]) {
        puVar18 = (undefined8 *)*puVar18;
      }
      pcVar16 = &local_78;
      if (0xf < local_60) {
        pcVar16 = pcVar14;
      }
      uVar20 = uVar5;
      if (uVar6 < uVar5) {
        uVar20 = uVar6;
      }
      if (uVar20 == 0) {
        uVar9 = 0;
      }
      else {
        uVar9 = memcmp(pcVar16,puVar18,uVar20);
      }
      if (uVar9 == 0) {
        if (uVar6 < uVar5) {
          uVar9 = 0xffffffff;
        }
        else {
          uVar9 = (uint)(uVar6 != uVar5);
        }
      }
      if ((int)uVar9 < 0) goto LAB_1800f72df;
    }
    plVar11 = (longlong *)puVar19[9];
    local_90 = puVar19[8];
    if (plVar11 != (longlong *)0x0) {
      LOCK();
      *(int *)(plVar11 + 1) = (int)plVar11[1] + 1;
      UNLOCK();
      pcVar14 = (char *)CONCAT71(uStack_77,local_78);
    }
    local_88 = plVar11;
    if (local_90 == 0) {
      cVar7 = FUN_18001dbc0(4);
      if (cVar7 != '\0') {
        pcVar14 = &local_78;
        if (0xf < local_60) {
          pcVar14 = (char *)CONCAT71(uStack_77,local_78);
        }
        uVar12 = FUN_18001db50();
        local_118 = CONCAT44(local_118._4_4_,0x3ef);
        local_110 = pcVar14;
        FUN_180015b40(uVar12,4,"[%s@%d] Point set mapping info is null, name=%s",
                      "CSingleModuleRst::GetPointset");
      }
      iVar8 = -0x1fffffe8;
LAB_1800f73cd:
      pcVar14 = (char *)CONCAT71(uStack_77,local_78);
    }
    else {
      if (*(int **)(local_90 + 0x30) == (int *)0x0) {
        cVar7 = FUN_18001dbc0(4);
        if (cVar7 != '\0') {
          uVar12 = FUN_18001db50();
          local_118 = CONCAT44(local_118._4_4_,0x3f5);
          FUN_180015b40(uVar12,4,"[%s@%d] Map view of file is null","CSingleModuleRst::GetPointset")
          ;
        }
        iVar8 = -0x1fffffeb;
        goto LAB_1800f73cd;
      }
      *local_e8 = **(int **)(local_90 + 0x30);
      *local_f0 = *(longlong *)(local_90 + 0x30) + 0x10;
      iVar8 = 0;
    }
    if (plVar11 != (longlong *)0x0) {
      LOCK();
      plVar1 = plVar11 + 1;
      *(int *)plVar1 = (int)*plVar1 + -1;
      UNLOCK();
      if ((int)*plVar1 == 0) {
        (**(code **)*plVar11)(plVar11);
        LOCK();
        piVar2 = (int *)((longlong)plVar11 + 0xc);
        *piVar2 = *piVar2 + -1;
        UNLOCK();
        if (*piVar2 == 0) {
          (**(code **)(*plVar11 + 8))(plVar11);
        }
      }
      goto LAB_1800f7410;
    }
  }
  if (0xf < local_60) {
    operator_delete(pcVar14);
  }
  local_60 = 0xf;
  local_68 = 0;
  local_78 = '\0';
LAB_1800f7438:
  if (local_a0 != (longlong *)0x0) {
    LOCK();
    plVar11 = local_a0 + 1;
    *(int *)plVar11 = (int)*plVar11 + -1;
    UNLOCK();
    if ((int)*plVar11 == 0) {
      (**(code **)*local_a0)(local_a0);
      LOCK();
      piVar2 = (int *)((longlong)local_a0 + 0xc);
      *piVar2 = *piVar2 + -1;
      UNLOCK();
      if (*piVar2 == 0) {
        (**(code **)(*local_a0 + 8))(local_a0);
      }
    }
  }
  return iVar8;
}

