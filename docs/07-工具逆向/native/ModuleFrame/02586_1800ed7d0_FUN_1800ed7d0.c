
/* WARNING: Function: __chkstk replaced with injection: alloca_probe */
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

undefined8 FUN_1800ed7d0(longlong param_1,int *param_2,int param_3)

{
  int iVar1;
  int iVar2;
  int *piVar3;
  char cVar4;
  undefined8 uVar5;
  undefined8 *puVar6;
  int *piVar7;
  int *piVar8;
  undefined8 *puVar9;
  int *piVar10;
  longlong lVar11;
  int *piVar12;
  int iVar13;
  int iVar14;
  int iVar15;
  int iVar16;
  longlong lVar17;
  undefined1 auStack_9438 [32];
  undefined4 local_9418;
  undefined8 *local_9410;
  int local_9408;
  int local_9400;
  undefined8 local_93f8;
  int local_93e8;
  int iStack_93e4;
  undefined8 uStack_93e0;
  undefined8 uStack_93d8;
  undefined8 uStack_93d0;
  undefined8 uStack_93c8;
  undefined8 local_93c0;
  undefined8 uStack_93b8;
  undefined8 local_93b0;
  undefined8 uStack_93a8;
  void *local_8f78 [3];
  ulonglong local_8f60;
  int local_8f58;
  int iStack_8f54;
  undefined8 auStack_8f50 [4577];
  ulonglong local_48;
  undefined8 uStack_40;
  
  uStack_40 = 0x1800ed7ee;
  local_93f8 = 0xfffffffffffffffe;
  local_48 = DAT_1802a6230 ^ (ulonglong)auStack_9438;
  if (param_2 == (int *)0x0) {
    return 0xe0000001;
  }
  FUN_1800edf80();
  iVar14 = *param_2;
  if (iVar14 != param_3) {
    cVar4 = FUN_18001dbc0(4);
    if (cVar4 != '\0') {
      uVar5 = FUN_18001db50();
      local_9410 = (undefined8 *)CONCAT44(local_9410._4_4_,iVar14);
      local_9418 = 0x11b;
      local_9408 = param_3;
      FUN_180015b40(uVar5,4,"[%s@%d] Data length mismatch, required=%d, actual=%d",
                    "CRunningPolicy::ReadPolicyInfoFromMem");
    }
    return 0xe0000018;
  }
  memset(&local_8f58,0,0x8f0c);
  iVar14 = param_2[1];
  if (iVar14 == -0x55443323) {
    local_8f58 = (int)(char)param_2[2];
    *(int *)(param_1 + 0x10) = local_8f58;
    if (local_8f58 == 2) {
      iVar14 = param_2[3];
      iVar13 = (int)(char)iVar14;
      piVar12 = param_2 + 4;
      iVar15 = 0;
      local_93e8 = 0;
      memset(&iStack_93e4,0,0x464);
      iVar16 = 0;
      if ((char)iVar14 < '\x01') {
        return 0;
      }
      lVar17 = 0;
      param_2 = param_2 + 6;
      do {
        local_93e8 = *piVar12;
        iStack_93e4 = param_2[-1];
        memset(&uStack_93e0,0,0x400);
        uStack_93e0 = *(undefined8 *)param_2;
        uStack_93d8 = *(undefined8 *)(param_2 + 2);
        uStack_93d0 = *(undefined8 *)(param_2 + 4);
        uStack_93c8 = *(undefined8 *)(param_2 + 6);
        local_93c0 = *(undefined8 *)(param_2 + 8);
        uStack_93b8 = *(undefined8 *)(param_2 + 10);
        local_93b0 = *(undefined8 *)(param_2 + 0xc);
        uStack_93a8 = *(undefined8 *)(param_2 + 0xe);
        lVar11 = 8;
        piVar3 = &local_93e8;
        puVar6 = auStack_8f50 + lVar17 * 0x8d;
        do {
          puVar9 = puVar6;
          piVar8 = piVar3;
          uVar5 = *(undefined8 *)(piVar8 + 2);
          *puVar9 = *(undefined8 *)piVar8;
          puVar9[1] = uVar5;
          uVar5 = *(undefined8 *)(piVar8 + 6);
          puVar9[2] = *(undefined8 *)(piVar8 + 4);
          puVar9[3] = uVar5;
          uVar5 = *(undefined8 *)(piVar8 + 10);
          puVar9[4] = *(undefined8 *)(piVar8 + 8);
          puVar9[5] = uVar5;
          uVar5 = *(undefined8 *)(piVar8 + 0xe);
          puVar9[6] = *(undefined8 *)(piVar8 + 0xc);
          puVar9[7] = uVar5;
          uVar5 = *(undefined8 *)(piVar8 + 0x12);
          puVar9[8] = *(undefined8 *)(piVar8 + 0x10);
          puVar9[9] = uVar5;
          uVar5 = *(undefined8 *)(piVar8 + 0x16);
          puVar9[10] = *(undefined8 *)(piVar8 + 0x14);
          puVar9[0xb] = uVar5;
          uVar5 = *(undefined8 *)(piVar8 + 0x1a);
          puVar9[0xc] = *(undefined8 *)(piVar8 + 0x18);
          puVar9[0xd] = uVar5;
          uVar5 = *(undefined8 *)(piVar8 + 0x1e);
          puVar9[0xe] = *(undefined8 *)(piVar8 + 0x1c);
          puVar9[0xf] = uVar5;
          lVar11 = lVar11 + -1;
          piVar3 = piVar8 + 0x20;
          puVar6 = puVar9 + 0x10;
        } while (lVar11 != 0);
        uVar5 = *(undefined8 *)(piVar8 + 0x22);
        puVar9[0x10] = *(undefined8 *)(piVar8 + 0x20);
        puVar9[0x11] = uVar5;
        uVar5 = *(undefined8 *)(piVar8 + 0x26);
        puVar9[0x12] = *(undefined8 *)(piVar8 + 0x24);
        puVar9[0x13] = uVar5;
        uVar5 = *(undefined8 *)(piVar8 + 0x2a);
        puVar9[0x14] = *(undefined8 *)(piVar8 + 0x28);
        puVar9[0x15] = uVar5;
        uVar5 = *(undefined8 *)(piVar8 + 0x2e);
        puVar9[0x16] = *(undefined8 *)(piVar8 + 0x2c);
        puVar9[0x17] = uVar5;
        iVar14 = piVar8[0x31];
        iVar1 = piVar8[0x32];
        iVar2 = piVar8[0x33];
        *(int *)(puVar9 + 0x18) = piVar8[0x30];
        *(int *)((longlong)puVar9 + 0xc4) = iVar14;
        *(int *)(puVar9 + 0x19) = iVar1;
        *(int *)((longlong)puVar9 + 0xcc) = iVar2;
        iVar14 = piVar8[0x35];
        iVar1 = piVar8[0x36];
        iVar2 = piVar8[0x37];
        *(int *)(puVar9 + 0x1a) = piVar8[0x34];
        *(int *)((longlong)puVar9 + 0xd4) = iVar14;
        *(int *)(puVar9 + 0x1b) = iVar1;
        *(int *)((longlong)puVar9 + 0xdc) = iVar2;
        puVar9[0x1c] = *(undefined8 *)(piVar8 + 0x38);
        iVar15 = iVar15 + 1;
        lVar17 = lVar17 + 1;
        if (((0x1f < iVar15) || ((iVar13 < 0x21 && (iVar15 == iVar13)))) || (iVar16 == iVar13 + -1))
        {
          iStack_8f54 = iVar15;
          cVar4 = FUN_18001dbc0(2);
          if (cVar4 != '\0') {
            uVar5 = FUN_18001db50();
            local_9410 = (undefined8 *)CONCAT44(local_9410._4_4_,iVar15);
            local_9418 = 0x145;
            local_9408 = iVar16;
            local_9400 = iVar13;
            FUN_180015b40(uVar5,2,
                          "[%s@%d] Set procedure running policy, inner arrysize=%d, index=%d, total num=%d"
                          ,"CRunningPolicy::ReadPolicyInfoFromMem");
          }
          FUN_1800ecaf0(param_1);
          cVar4 = FUN_18001dbc0(2);
          if (cVar4 != '\0') {
            puVar6 = (undefined8 *)FUN_180107a70(local_8f78,&local_8f58);
            if (0xf < (ulonglong)puVar6[3]) {
              puVar6 = (undefined8 *)*puVar6;
            }
            uVar5 = FUN_18001db50();
            local_9418 = 0x147;
            local_9410 = puVar6;
            FUN_180015b40(uVar5,2,"[%s@%d] %s","CRunningPolicy::ReadPolicyInfoFromMem");
            if (0xf < local_8f60) {
              operator_delete(local_8f78[0]);
            }
          }
          iVar15 = 0;
          lVar17 = 0;
        }
        piVar12 = piVar12 + 0x2a;
        param_2 = param_2 + 0x2a;
        iVar16 = iVar16 + 1;
      } while (iVar16 < iVar13);
      return 0;
    }
    FUN_1800ecaf0(param_1,&local_8f58);
    cVar4 = FUN_18001dbc0(2);
    if (cVar4 == '\0') {
      return 0;
    }
    local_9410 = (undefined8 *)FUN_180107a70(local_8f78,&local_8f58);
    if (0xf < (ulonglong)local_9410[3]) {
      local_9410 = (undefined8 *)*local_9410;
    }
    uVar5 = FUN_18001db50();
    local_9418 = 0x152;
    FUN_180015b40(uVar5,2,"[%s@%d] %s","CRunningPolicy::ReadPolicyInfoFromMem");
  }
  else if (iVar14 == -0x55443312) {
    local_8f58 = (int)(char)param_2[2];
    *(int *)(param_1 + 0x10) = local_8f58;
    if (local_8f58 == 2) {
      iVar14 = (int)(char)param_2[3];
      piVar12 = param_2 + 4;
      iVar13 = 0;
      iVar15 = 0;
      if ((char)param_2[3] < '\x01') {
        return 0;
      }
      lVar17 = 0;
      do {
        lVar11 = 8;
        piVar3 = piVar12;
        piVar8 = &local_93e8;
        do {
          piVar10 = piVar8;
          piVar7 = piVar3;
          uVar5 = *(undefined8 *)(piVar7 + 2);
          *(undefined8 *)piVar10 = *(undefined8 *)piVar7;
          *(undefined8 *)(piVar10 + 2) = uVar5;
          uVar5 = *(undefined8 *)(piVar7 + 6);
          *(undefined8 *)(piVar10 + 4) = *(undefined8 *)(piVar7 + 4);
          *(undefined8 *)(piVar10 + 6) = uVar5;
          uVar5 = *(undefined8 *)(piVar7 + 10);
          *(undefined8 *)(piVar10 + 8) = *(undefined8 *)(piVar7 + 8);
          *(undefined8 *)(piVar10 + 10) = uVar5;
          uVar5 = *(undefined8 *)(piVar7 + 0xe);
          *(undefined8 *)(piVar10 + 0xc) = *(undefined8 *)(piVar7 + 0xc);
          *(undefined8 *)(piVar10 + 0xe) = uVar5;
          uVar5 = *(undefined8 *)(piVar7 + 0x12);
          *(undefined8 *)(piVar10 + 0x10) = *(undefined8 *)(piVar7 + 0x10);
          *(undefined8 *)(piVar10 + 0x12) = uVar5;
          uVar5 = *(undefined8 *)(piVar7 + 0x16);
          *(undefined8 *)(piVar10 + 0x14) = *(undefined8 *)(piVar7 + 0x14);
          *(undefined8 *)(piVar10 + 0x16) = uVar5;
          uVar5 = *(undefined8 *)(piVar7 + 0x1a);
          *(undefined8 *)(piVar10 + 0x18) = *(undefined8 *)(piVar7 + 0x18);
          *(undefined8 *)(piVar10 + 0x1a) = uVar5;
          uVar5 = *(undefined8 *)(piVar7 + 0x1e);
          *(undefined8 *)(piVar10 + 0x1c) = *(undefined8 *)(piVar7 + 0x1c);
          *(undefined8 *)(piVar10 + 0x1e) = uVar5;
          lVar11 = lVar11 + -1;
          piVar3 = piVar7 + 0x20;
          piVar8 = piVar10 + 0x20;
        } while (lVar11 != 0);
        uVar5 = *(undefined8 *)(piVar7 + 0x22);
        *(undefined8 *)(piVar10 + 0x20) = *(undefined8 *)(piVar7 + 0x20);
        *(undefined8 *)(piVar10 + 0x22) = uVar5;
        uVar5 = *(undefined8 *)(piVar7 + 0x26);
        *(undefined8 *)(piVar10 + 0x24) = *(undefined8 *)(piVar7 + 0x24);
        *(undefined8 *)(piVar10 + 0x26) = uVar5;
        uVar5 = *(undefined8 *)(piVar7 + 0x2a);
        *(undefined8 *)(piVar10 + 0x28) = *(undefined8 *)(piVar7 + 0x28);
        *(undefined8 *)(piVar10 + 0x2a) = uVar5;
        uVar5 = *(undefined8 *)(piVar7 + 0x2e);
        *(undefined8 *)(piVar10 + 0x2c) = *(undefined8 *)(piVar7 + 0x2c);
        *(undefined8 *)(piVar10 + 0x2e) = uVar5;
        uVar5 = *(undefined8 *)(piVar7 + 0x32);
        *(undefined8 *)(piVar10 + 0x30) = *(undefined8 *)(piVar7 + 0x30);
        *(undefined8 *)(piVar10 + 0x32) = uVar5;
        uVar5 = *(undefined8 *)(piVar7 + 0x36);
        *(undefined8 *)(piVar10 + 0x34) = *(undefined8 *)(piVar7 + 0x34);
        *(undefined8 *)(piVar10 + 0x36) = uVar5;
        *(undefined8 *)(piVar10 + 0x38) = *(undefined8 *)(piVar7 + 0x38);
        piVar12 = piVar12 + 0x11a;
        lVar11 = 8;
        piVar3 = &local_93e8;
        puVar6 = auStack_8f50 + lVar17 * 0x8d;
        do {
          puVar9 = puVar6;
          piVar8 = piVar3;
          uVar5 = *(undefined8 *)(piVar8 + 2);
          *puVar9 = *(undefined8 *)piVar8;
          puVar9[1] = uVar5;
          uVar5 = *(undefined8 *)(piVar8 + 6);
          puVar9[2] = *(undefined8 *)(piVar8 + 4);
          puVar9[3] = uVar5;
          uVar5 = *(undefined8 *)(piVar8 + 10);
          puVar9[4] = *(undefined8 *)(piVar8 + 8);
          puVar9[5] = uVar5;
          uVar5 = *(undefined8 *)(piVar8 + 0xe);
          puVar9[6] = *(undefined8 *)(piVar8 + 0xc);
          puVar9[7] = uVar5;
          uVar5 = *(undefined8 *)(piVar8 + 0x12);
          puVar9[8] = *(undefined8 *)(piVar8 + 0x10);
          puVar9[9] = uVar5;
          uVar5 = *(undefined8 *)(piVar8 + 0x16);
          puVar9[10] = *(undefined8 *)(piVar8 + 0x14);
          puVar9[0xb] = uVar5;
          uVar5 = *(undefined8 *)(piVar8 + 0x1a);
          puVar9[0xc] = *(undefined8 *)(piVar8 + 0x18);
          puVar9[0xd] = uVar5;
          uVar5 = *(undefined8 *)(piVar8 + 0x1e);
          puVar9[0xe] = *(undefined8 *)(piVar8 + 0x1c);
          puVar9[0xf] = uVar5;
          lVar11 = lVar11 + -1;
          piVar3 = piVar8 + 0x20;
          puVar6 = puVar9 + 0x10;
        } while (lVar11 != 0);
        uVar5 = *(undefined8 *)(piVar8 + 0x22);
        puVar9[0x10] = *(undefined8 *)(piVar8 + 0x20);
        puVar9[0x11] = uVar5;
        uVar5 = *(undefined8 *)(piVar8 + 0x26);
        puVar9[0x12] = *(undefined8 *)(piVar8 + 0x24);
        puVar9[0x13] = uVar5;
        uVar5 = *(undefined8 *)(piVar8 + 0x2a);
        puVar9[0x14] = *(undefined8 *)(piVar8 + 0x28);
        puVar9[0x15] = uVar5;
        uVar5 = *(undefined8 *)(piVar8 + 0x2e);
        puVar9[0x16] = *(undefined8 *)(piVar8 + 0x2c);
        puVar9[0x17] = uVar5;
        iVar16 = piVar8[0x31];
        iVar1 = piVar8[0x32];
        iVar2 = piVar8[0x33];
        *(int *)(puVar9 + 0x18) = piVar8[0x30];
        *(int *)((longlong)puVar9 + 0xc4) = iVar16;
        *(int *)(puVar9 + 0x19) = iVar1;
        *(int *)((longlong)puVar9 + 0xcc) = iVar2;
        iVar16 = piVar8[0x35];
        iVar1 = piVar8[0x36];
        iVar2 = piVar8[0x37];
        *(int *)(puVar9 + 0x1a) = piVar8[0x34];
        *(int *)((longlong)puVar9 + 0xd4) = iVar16;
        *(int *)(puVar9 + 0x1b) = iVar1;
        *(int *)((longlong)puVar9 + 0xdc) = iVar2;
        puVar9[0x1c] = *(undefined8 *)(piVar8 + 0x38);
        iVar13 = iVar13 + 1;
        lVar17 = lVar17 + 1;
        if ((0x1f < iVar13) || (((iVar14 < 0x21 && (iVar13 == iVar14)) || (iVar15 == iVar14 + -1))))
        {
          iStack_8f54 = iVar13;
          cVar4 = FUN_18001dbc0(2);
          if (cVar4 != '\0') {
            uVar5 = FUN_18001db50();
            local_9410 = (undefined8 *)CONCAT44(local_9410._4_4_,iVar13);
            local_9418 = 0x16f;
            local_9408 = iVar15;
            local_9400 = iVar14;
            FUN_180015b40(uVar5,2,
                          "[%s@%d] Set procedure running policy, inner arrysize=%d, index=%d, total num=%d"
                          ,"CRunningPolicy::ReadPolicyInfoFromMem");
          }
          FUN_1800ecaf0(param_1,&local_8f58);
          cVar4 = FUN_18001dbc0(2);
          if (cVar4 != '\0') {
            puVar6 = (undefined8 *)FUN_180107a70(local_8f78,&local_8f58);
            if (0xf < (ulonglong)puVar6[3]) {
              puVar6 = (undefined8 *)*puVar6;
            }
            uVar5 = FUN_18001db50();
            local_9418 = 0x171;
            local_9410 = puVar6;
            FUN_180015b40(uVar5,2,"[%s@%d] %s","CRunningPolicy::ReadPolicyInfoFromMem");
            if (0xf < local_8f60) {
              operator_delete(local_8f78[0]);
            }
          }
          iVar13 = 0;
          lVar17 = 0;
        }
        iVar15 = iVar15 + 1;
      } while (iVar15 < iVar14);
      return 0;
    }
    FUN_1800ecaf0(param_1,&local_8f58);
    cVar4 = FUN_18001dbc0(2);
    if (cVar4 == '\0') {
      return 0;
    }
    local_9410 = (undefined8 *)FUN_180107a70(local_8f78,&local_8f58);
    if (0xf < (ulonglong)local_9410[3]) {
      local_9410 = (undefined8 *)*local_9410;
    }
    uVar5 = FUN_18001db50();
    local_9418 = 0x179;
    FUN_180015b40(uVar5,2,"[%s@%d] %s","CRunningPolicy::ReadPolicyInfoFromMem");
  }
  else {
    lVar17 = 0x11e;
    piVar12 = &local_8f58;
    piVar3 = param_2 + 1;
    do {
      piVar7 = piVar3;
      piVar8 = piVar12;
      uVar5 = *(undefined8 *)(piVar7 + 2);
      *(undefined8 *)piVar8 = *(undefined8 *)piVar7;
      *(undefined8 *)(piVar8 + 2) = uVar5;
      uVar5 = *(undefined8 *)(piVar7 + 6);
      *(undefined8 *)(piVar8 + 4) = *(undefined8 *)(piVar7 + 4);
      *(undefined8 *)(piVar8 + 6) = uVar5;
      uVar5 = *(undefined8 *)(piVar7 + 10);
      *(undefined8 *)(piVar8 + 8) = *(undefined8 *)(piVar7 + 8);
      *(undefined8 *)(piVar8 + 10) = uVar5;
      uVar5 = *(undefined8 *)(piVar7 + 0xe);
      *(undefined8 *)(piVar8 + 0xc) = *(undefined8 *)(piVar7 + 0xc);
      *(undefined8 *)(piVar8 + 0xe) = uVar5;
      uVar5 = *(undefined8 *)(piVar7 + 0x12);
      *(undefined8 *)(piVar8 + 0x10) = *(undefined8 *)(piVar7 + 0x10);
      *(undefined8 *)(piVar8 + 0x12) = uVar5;
      uVar5 = *(undefined8 *)(piVar7 + 0x16);
      *(undefined8 *)(piVar8 + 0x14) = *(undefined8 *)(piVar7 + 0x14);
      *(undefined8 *)(piVar8 + 0x16) = uVar5;
      iVar14 = piVar7[0x19];
      iVar13 = piVar7[0x1a];
      iVar15 = piVar7[0x1b];
      piVar8[0x18] = piVar7[0x18];
      piVar8[0x19] = iVar14;
      piVar8[0x1a] = iVar13;
      piVar8[0x1b] = iVar15;
      iVar14 = piVar7[0x1d];
      iVar13 = piVar7[0x1e];
      iVar15 = piVar7[0x1f];
      piVar8[0x1c] = piVar7[0x1c];
      piVar8[0x1d] = iVar14;
      piVar8[0x1e] = iVar13;
      piVar8[0x1f] = iVar15;
      lVar17 = lVar17 + -1;
      piVar12 = piVar8 + 0x20;
      piVar3 = piVar7 + 0x20;
    } while (lVar17 != 0);
    *(undefined8 *)(piVar8 + 0x20) = *(undefined8 *)(piVar7 + 0x20);
    piVar8[0x22] = piVar7[0x22];
    FUN_1800ecaf0(param_1,&local_8f58);
    cVar4 = FUN_18001dbc0(2);
    if (cVar4 == '\0') {
      return 0;
    }
    local_9410 = (undefined8 *)FUN_180107a70(local_8f78,&local_8f58);
    if (0xf < (ulonglong)local_9410[3]) {
      local_9410 = (undefined8 *)*local_9410;
    }
    uVar5 = FUN_18001db50();
    local_9418 = 0x180;
    FUN_180015b40(uVar5,2,"[%s@%d] %s","CRunningPolicy::ReadPolicyInfoFromMem");
  }
  if (0xf < local_8f60) {
    operator_delete(local_8f78[0]);
  }
  return 0;
}

