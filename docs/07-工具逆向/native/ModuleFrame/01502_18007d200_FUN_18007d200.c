
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */
/* WARNING: Type propagation algorithm not settling */
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

int FUN_18007d200(longlong param_1,int param_2,int param_3,int *param_4,undefined4 *param_5)

{
  int iVar1;
  int *piVar2;
  longlong *plVar3;
  undefined4 uVar4;
  undefined4 uVar5;
  undefined4 uVar6;
  bool bVar7;
  int *piVar8;
  undefined8 *puVar9;
  undefined8 *puVar10;
  longlong *plVar11;
  char cVar12;
  int iVar13;
  undefined8 uVar14;
  longlong *plVar15;
  undefined8 *puVar16;
  int *piVar17;
  undefined8 *puVar18;
  longlong lVar19;
  int *piVar20;
  longlong *plVar21;
  int iVar22;
  int iVar23;
  undefined4 extraout_XMM0_Da;
  undefined1 auStack_208 [32];
  undefined1 *local_1e8;
  int local_1e0;
  int local_1d8;
  int local_1d0;
  int local_1c8 [2];
  int *local_1c0;
  undefined4 *local_1b8;
  int *local_1b0;
  longlong local_1a8;
  undefined8 local_1a0;
  longlong local_198;
  undefined8 local_188 [34];
  longlong local_78 [2];
  undefined8 local_68;
  ulonglong local_60;
  ulonglong local_58;
  
  local_1a0 = 0xfffffffffffffffe;
  local_58 = DAT_1802a6230 ^ (ulonglong)auStack_208;
  local_1b8 = param_5;
  if ((param_4 == (int *)0x0) || (param_5 == (undefined4 *)0x0)) {
    iVar22 = -0x1fffffff;
  }
  else {
    local_1c8[0] = param_2;
    local_1b0 = param_4;
    local_1a8 = param_1;
    memset(param_4,0,0x19cc);
    iVar22 = 0;
    lVar19 = param_1 + 0x28;
    local_198 = lVar19;
    iVar13 = _Mtx_lock(lVar19);
    if (iVar13 != 0) {
      std::_Throw_C_error(iVar13);
    }
    plVar15 = (longlong *)(param_1 + 8);
    piVar2 = (int *)*plVar15;
    cVar12 = *(char *)((longlong)*(int **)(piVar2 + 2) + 0x19);
    piVar8 = piVar2;
    piVar20 = *(int **)(piVar2 + 2);
    while (cVar12 == '\0') {
      if (piVar20[8] < local_1c8[0]) {
        piVar17 = *(int **)(piVar20 + 4);
        piVar20 = piVar8;
      }
      else {
        piVar17 = *(int **)piVar20;
      }
      piVar8 = piVar20;
      piVar20 = piVar17;
      cVar12 = *(char *)((longlong)piVar17 + 0x19);
    }
    if ((piVar8 == piVar2) || (local_1c0 = piVar8, local_1c8[0] < piVar8[8])) {
      local_1c0 = local_1c8;
      local_1e8 = (undefined1 *)FUN_18007eaf0(plVar15,local_1c8[0],&local_1c0);
      FUN_18007eb70(plVar15,&local_1c0,piVar8,local_1e8 + 0x20);
    }
    piVar2 = *(int **)(local_1c0 + 0xc);
    local_1c0 = piVar2;
    iVar13 = _Mtx_unlock(lVar19);
    if (iVar13 != 0) {
      std::_Throw_C_error(iVar13);
    }
    iVar13 = (int)piVar2;
    if (param_3 + 10 < iVar13) {
      iVar13 = param_3 + 10;
    }
    if (param_3 < iVar13) {
      local_60 = 0xf;
      local_68 = 0;
      local_78[0]._0_1_ = 0;
      FUN_180006300(local_78,&DAT_18021cf35,0);
      cVar12 = FUN_18001dbc0(0);
      iVar23 = 0;
      if (cVar12 != '\0') {
        uVar14 = FUN_18001db50();
        local_1e0 = local_1c8[0];
        local_1e8 = (undefined1 *)CONCAT44(local_1e8._4_4_,0x8a);
        local_1d8 = param_3;
        local_1d0 = iVar13;
        FUN_180015b40(uVar14,0,"[%s@%d] Procedure id=%d, nIndex=%d, nEndIndex=%d",
                      "CCustomOutputMapping::GetCustomOutput");
        iVar23 = 0;
      }
      do {
        bVar7 = false;
        plVar15 = (longlong *)FUN_18007d700(local_1a8,local_1c8[0]);
        if (plVar15[1] == 0) {
          iVar22 = -0x1ffffce5;
LAB_18007d568:
          cVar12 = FUN_18001dbc0(4);
          if (cVar12 != '\0') {
            if ((DAT_1802b2218 & 1) == 0) {
              DAT_1802b2218 = DAT_1802b2218 | 1;
              _DAT_1802b2230 = 1;
              DAT_1802b2238 = 0;
              DAT_1802b2240 = 0;
              uRam00000001802b2248 = 0;
              DAT_1802b2250 = 0;
              uRam00000001802b2258 = 0;
              DAT_1802b2260 = 0;
              uRam00000001802b2268 = 0;
              _DAT_1802b2270 = 0;
              atexit(thunk_FUN_18001da80);
            }
            local_1e8 = (undefined1 *)CONCAT44(local_1e8._4_4_,0x98);
            local_1e0 = param_3;
            FUN_180015b40(&DAT_1802b2230,4,"[%s@%d] Get single custom output error, index=%d",
                          "CCustomOutputMapping::GetCustomOutput");
          }
          break;
        }
        plVar15 = (longlong *)*plVar15;
        plVar21 = (longlong *)*plVar15;
        iVar22 = 0;
        if (plVar21 != plVar15) {
LAB_18007d3e0:
          if (iVar22 != param_3) goto code_r0x00018007d3e9;
          if (local_78 != plVar21 + 4) {
            FUN_180006470(local_78,plVar21 + 4,0,0xffffffffffffffff);
          }
          iVar23 = (int)plVar21[8];
          lVar19 = 2;
          puVar9 = (undefined8 *)plVar21[9];
          puVar10 = local_188;
          do {
            puVar18 = puVar10;
            puVar16 = puVar9;
            uVar14 = puVar16[1];
            *puVar18 = *puVar16;
            puVar18[1] = uVar14;
            uVar14 = puVar16[3];
            puVar18[2] = puVar16[2];
            puVar18[3] = uVar14;
            uVar14 = puVar16[5];
            puVar18[4] = puVar16[4];
            puVar18[5] = uVar14;
            uVar14 = puVar16[7];
            puVar18[6] = puVar16[6];
            puVar18[7] = uVar14;
            uVar14 = puVar16[9];
            puVar18[8] = puVar16[8];
            puVar18[9] = uVar14;
            uVar14 = puVar16[0xb];
            puVar18[10] = puVar16[10];
            puVar18[0xb] = uVar14;
            uVar14 = puVar16[0xd];
            puVar18[0xc] = puVar16[0xc];
            puVar18[0xd] = uVar14;
            uVar4 = *(undefined4 *)((longlong)puVar16 + 0x74);
            uVar5 = *(undefined4 *)(puVar16 + 0xf);
            uVar6 = *(undefined4 *)((longlong)puVar16 + 0x7c);
            *(undefined4 *)(puVar18 + 0xe) = *(undefined4 *)(puVar16 + 0xe);
            *(undefined4 *)((longlong)puVar18 + 0x74) = uVar4;
            *(undefined4 *)(puVar18 + 0xf) = uVar5;
            *(undefined4 *)((longlong)puVar18 + 0x7c) = uVar6;
            lVar19 = lVar19 + -1;
            puVar9 = puVar16 + 0x10;
            puVar10 = puVar18 + 0x10;
          } while (lVar19 != 0);
          uVar4 = *(undefined4 *)((longlong)puVar16 + 0x84);
          uVar5 = *(undefined4 *)(puVar16 + 0x11);
          uVar6 = *(undefined4 *)((longlong)puVar16 + 0x8c);
          *(undefined4 *)(puVar18 + 0x10) = *(undefined4 *)(puVar16 + 0x10);
          *(undefined4 *)((longlong)puVar18 + 0x84) = uVar4;
          *(undefined4 *)(puVar18 + 0x11) = uVar5;
          *(undefined4 *)((longlong)puVar18 + 0x8c) = uVar6;
          bVar7 = true;
        }
LAB_18007d4da:
        iVar22 = -0x1fffffec;
        if (bVar7) {
          iVar22 = 0;
        }
        if (iVar22 != 0) goto LAB_18007d568;
        iVar1 = *local_1b0;
        *local_1b0 = iVar1 + 1;
        local_1b0[(longlong)iVar1 * 0xa5 + 1] = iVar23;
        local_1e8 = (undefined1 *)local_78;
        if (0xf < local_60) {
          local_1e8 = (undefined1 *)CONCAT71(local_78[0]._1_7_,(undefined1)local_78[0]);
        }
        _snprintf_s((char *)(local_1b0 + (longlong)iVar1 * 0xa5 + 2),0x80,0xffffffffffffffff,"%s");
        FUN_18007d820(extraout_XMM0_Da,local_188);
        param_3 = param_3 + 1;
      } while (param_3 < iVar13);
      *local_1b8 = (int)local_1c0;
      if (0xf < local_60) {
        operator_delete((void *)CONCAT71(local_78[0]._1_7_,(undefined1)local_78[0]));
      }
    }
  }
  return iVar22;
code_r0x00018007d3e9:
  if (*(char *)((longlong)plVar21 + 0x19) == '\0') {
    plVar3 = (longlong *)plVar21[2];
    if (*(char *)((longlong)plVar3 + 0x19) == '\0') {
      cVar12 = *(char *)(*plVar3 + 0x19);
      plVar21 = plVar3;
      plVar3 = (longlong *)*plVar3;
      while (cVar12 == '\0') {
        cVar12 = *(char *)(*plVar3 + 0x19);
        plVar21 = plVar3;
        plVar3 = (longlong *)*plVar3;
      }
    }
    else {
      cVar12 = *(char *)(plVar21[1] + 0x19);
      plVar11 = (longlong *)plVar21[1];
      plVar3 = plVar21;
      while ((plVar21 = plVar11, cVar12 == '\0' && (plVar3 == (longlong *)plVar21[2]))) {
        cVar12 = *(char *)(plVar21[1] + 0x19);
        plVar11 = (longlong *)plVar21[1];
        plVar3 = plVar21;
      }
    }
  }
  iVar22 = iVar22 + 1;
  if (plVar21 == plVar15) goto LAB_18007d4da;
  goto LAB_18007d3e0;
}

