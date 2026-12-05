
/* WARNING: Function: __chkstk replaced with injection: alloca_probe */
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

undefined8 FUN_1800ed3b0(longlong param_1,int *param_2,int param_3,int *param_4)

{
  undefined8 *puVar1;
  undefined8 *puVar2;
  undefined8 *puVar3;
  longlong *plVar4;
  longlong *plVar5;
  int iVar6;
  int iVar7;
  longlong lVar8;
  int *piVar9;
  longlong *plVar10;
  char cVar11;
  int iVar12;
  int iVar13;
  undefined8 uVar14;
  longlong *plVar15;
  int *piVar16;
  undefined8 *puVar17;
  longlong *plVar18;
  int *piVar19;
  int *piVar20;
  longlong *plVar21;
  longlong lVar22;
  longlong *plVar23;
  undefined1 auStack_8f98 [32];
  undefined4 local_8f78;
  undefined8 *local_8f70;
  undefined8 local_8f68;
  void *local_8f60 [3];
  ulonglong local_8f48;
  int local_8f38;
  int iStack_8f34;
  longlong alStack_8f30 [4577];
  ulonglong local_28;
  undefined8 uStack_20;
  
  uStack_20 = 0x1800ed3bf;
  local_8f68 = 0xfffffffffffffffe;
  local_28 = DAT_1802a6230 ^ (ulonglong)auStack_8f98;
  iVar12 = FUN_1800ed320();
  if (param_3 < iVar12) {
    uVar14 = 0xe0000012;
  }
  else if (param_2 == (int *)0x0) {
    uVar14 = 0xe0000001;
  }
  else {
    *param_2 = iVar12;
    if (DAT_1802a66bc < 5) {
      memset(&local_8f38,0,0x8f0c);
      local_8f38 = *(int *)(param_1 + 0x10);
      if (*(int *)(param_1 + 0x10) == 2) {
        plVar4 = *(longlong **)(param_1 + 0x18);
        plVar15 = (longlong *)*plVar4;
        if (plVar15 != plVar4) {
          plVar23 = alStack_8f30;
          do {
            lVar22 = 8;
            plVar5 = plVar15 + 4;
            plVar10 = plVar23;
            do {
              plVar21 = plVar10;
              plVar18 = plVar5;
              lVar8 = plVar18[1];
              *plVar21 = *plVar18;
              plVar21[1] = lVar8;
              lVar8 = plVar18[3];
              plVar21[2] = plVar18[2];
              plVar21[3] = lVar8;
              lVar8 = plVar18[5];
              plVar21[4] = plVar18[4];
              plVar21[5] = lVar8;
              lVar8 = plVar18[7];
              plVar21[6] = plVar18[6];
              plVar21[7] = lVar8;
              lVar8 = plVar18[9];
              plVar21[8] = plVar18[8];
              plVar21[9] = lVar8;
              lVar8 = plVar18[0xb];
              plVar21[10] = plVar18[10];
              plVar21[0xb] = lVar8;
              lVar8 = plVar18[0xd];
              plVar21[0xc] = plVar18[0xc];
              plVar21[0xd] = lVar8;
              lVar8 = plVar18[0xf];
              plVar21[0xe] = plVar18[0xe];
              plVar21[0xf] = lVar8;
              lVar22 = lVar22 + -1;
              plVar5 = plVar18 + 0x10;
              plVar10 = plVar21 + 0x10;
            } while (lVar22 != 0);
            lVar22 = plVar18[0x11];
            plVar21[0x10] = plVar18[0x10];
            plVar21[0x11] = lVar22;
            lVar22 = plVar18[0x13];
            plVar21[0x12] = plVar18[0x12];
            plVar21[0x13] = lVar22;
            lVar22 = plVar18[0x15];
            plVar21[0x14] = plVar18[0x14];
            plVar21[0x15] = lVar22;
            lVar22 = plVar18[0x17];
            plVar21[0x16] = plVar18[0x16];
            plVar21[0x17] = lVar22;
            lVar22 = plVar18[0x19];
            plVar21[0x18] = plVar18[0x18];
            plVar21[0x19] = lVar22;
            lVar22 = plVar18[0x1b];
            plVar21[0x1a] = plVar18[0x1a];
            plVar21[0x1b] = lVar22;
            plVar21[0x1c] = plVar18[0x1c];
            iStack_8f34 = iStack_8f34 + 1;
            plVar23 = plVar23 + 0x8d;
            if (*(char *)((longlong)plVar15 + 0x19) == '\0') {
              plVar5 = (longlong *)plVar15[2];
              if (*(char *)((longlong)plVar5 + 0x19) == '\0') {
                cVar11 = *(char *)(*plVar5 + 0x19);
                plVar15 = plVar5;
                plVar5 = (longlong *)*plVar5;
                while (cVar11 == '\0') {
                  cVar11 = *(char *)(*plVar5 + 0x19);
                  plVar15 = plVar5;
                  plVar5 = (longlong *)*plVar5;
                }
              }
              else {
                cVar11 = *(char *)(plVar15[1] + 0x19);
                plVar10 = (longlong *)plVar15[1];
                plVar5 = plVar15;
                while ((plVar15 = plVar10, cVar11 == '\0' && (plVar5 == (longlong *)plVar15[2]))) {
                  cVar11 = *(char *)(plVar15[1] + 0x19);
                  plVar10 = (longlong *)plVar15[1];
                  plVar5 = plVar15;
                }
              }
            }
          } while (plVar15 != plVar4);
        }
      }
      lVar22 = 0x11e;
      piVar9 = &local_8f38;
      piVar20 = param_2 + 1;
      do {
        piVar19 = piVar20;
        piVar16 = piVar9;
        uVar14 = *(undefined8 *)(piVar16 + 2);
        *(undefined8 *)piVar19 = *(undefined8 *)piVar16;
        *(undefined8 *)(piVar19 + 2) = uVar14;
        uVar14 = *(undefined8 *)(piVar16 + 6);
        *(undefined8 *)(piVar19 + 4) = *(undefined8 *)(piVar16 + 4);
        *(undefined8 *)(piVar19 + 6) = uVar14;
        uVar14 = *(undefined8 *)(piVar16 + 10);
        *(undefined8 *)(piVar19 + 8) = *(undefined8 *)(piVar16 + 8);
        *(undefined8 *)(piVar19 + 10) = uVar14;
        uVar14 = *(undefined8 *)(piVar16 + 0xe);
        *(undefined8 *)(piVar19 + 0xc) = *(undefined8 *)(piVar16 + 0xc);
        *(undefined8 *)(piVar19 + 0xe) = uVar14;
        uVar14 = *(undefined8 *)(piVar16 + 0x12);
        *(undefined8 *)(piVar19 + 0x10) = *(undefined8 *)(piVar16 + 0x10);
        *(undefined8 *)(piVar19 + 0x12) = uVar14;
        uVar14 = *(undefined8 *)(piVar16 + 0x16);
        *(undefined8 *)(piVar19 + 0x14) = *(undefined8 *)(piVar16 + 0x14);
        *(undefined8 *)(piVar19 + 0x16) = uVar14;
        iVar13 = piVar16[0x19];
        iVar6 = piVar16[0x1a];
        iVar7 = piVar16[0x1b];
        piVar19[0x18] = piVar16[0x18];
        piVar19[0x19] = iVar13;
        piVar19[0x1a] = iVar6;
        piVar19[0x1b] = iVar7;
        iVar13 = piVar16[0x1d];
        iVar6 = piVar16[0x1e];
        iVar7 = piVar16[0x1f];
        piVar19[0x1c] = piVar16[0x1c];
        piVar19[0x1d] = iVar13;
        piVar19[0x1e] = iVar6;
        piVar19[0x1f] = iVar7;
        lVar22 = lVar22 + -1;
        piVar9 = piVar16 + 0x20;
        piVar20 = piVar19 + 0x20;
      } while (lVar22 != 0);
      *(undefined8 *)(piVar19 + 0x20) = *(undefined8 *)(piVar16 + 0x20);
      piVar19[0x22] = piVar16[0x22];
      cVar11 = FUN_18001dbc0(2);
      if (cVar11 != '\0') {
        local_8f70 = (undefined8 *)FUN_180107a70(local_8f60,&local_8f38);
        if (0xf < (ulonglong)local_8f70[3]) {
          local_8f70 = (undefined8 *)*local_8f70;
        }
        uVar14 = FUN_18001db50();
        local_8f78 = 0x102;
        FUN_180015b40(uVar14,2,"[%s@%d] %s","CRunningPolicy::WritePolicyInfoToMem");
        if (0xf < local_8f48) {
          operator_delete(local_8f60[0]);
        }
      }
    }
    else {
      iVar13 = -0x55443323;
      if (0xc < DAT_1802a66bc) {
        iVar13 = -0x55443312;
      }
      param_2[1] = iVar13;
      param_2[2] = *(int *)(param_1 + 0x10);
      if (*(int *)(param_1 + 0x10) == 2) {
        param_2[3] = *(int *)(param_1 + 0x20);
        param_2 = param_2 + 4;
        puVar1 = *(undefined8 **)(param_1 + 0x18);
        puVar2 = (undefined8 *)*puVar1;
        while (puVar2 != puVar1) {
          lVar22 = 8;
          puVar3 = puVar2 + 4;
          piVar9 = param_2;
          do {
            piVar20 = piVar9;
            puVar17 = puVar3;
            uVar14 = puVar17[1];
            *(undefined8 *)piVar20 = *puVar17;
            *(undefined8 *)(piVar20 + 2) = uVar14;
            uVar14 = puVar17[3];
            *(undefined8 *)(piVar20 + 4) = puVar17[2];
            *(undefined8 *)(piVar20 + 6) = uVar14;
            uVar14 = puVar17[5];
            *(undefined8 *)(piVar20 + 8) = puVar17[4];
            *(undefined8 *)(piVar20 + 10) = uVar14;
            uVar14 = puVar17[7];
            *(undefined8 *)(piVar20 + 0xc) = puVar17[6];
            *(undefined8 *)(piVar20 + 0xe) = uVar14;
            uVar14 = puVar17[9];
            *(undefined8 *)(piVar20 + 0x10) = puVar17[8];
            *(undefined8 *)(piVar20 + 0x12) = uVar14;
            uVar14 = puVar17[0xb];
            *(undefined8 *)(piVar20 + 0x14) = puVar17[10];
            *(undefined8 *)(piVar20 + 0x16) = uVar14;
            uVar14 = puVar17[0xd];
            *(undefined8 *)(piVar20 + 0x18) = puVar17[0xc];
            *(undefined8 *)(piVar20 + 0x1a) = uVar14;
            uVar14 = puVar17[0xf];
            *(undefined8 *)(piVar20 + 0x1c) = puVar17[0xe];
            *(undefined8 *)(piVar20 + 0x1e) = uVar14;
            lVar22 = lVar22 + -1;
            puVar3 = puVar17 + 0x10;
            piVar9 = piVar20 + 0x20;
          } while (lVar22 != 0);
          uVar14 = puVar17[0x11];
          *(undefined8 *)(piVar20 + 0x20) = puVar17[0x10];
          *(undefined8 *)(piVar20 + 0x22) = uVar14;
          uVar14 = puVar17[0x13];
          *(undefined8 *)(piVar20 + 0x24) = puVar17[0x12];
          *(undefined8 *)(piVar20 + 0x26) = uVar14;
          uVar14 = puVar17[0x15];
          *(undefined8 *)(piVar20 + 0x28) = puVar17[0x14];
          *(undefined8 *)(piVar20 + 0x2a) = uVar14;
          uVar14 = puVar17[0x17];
          *(undefined8 *)(piVar20 + 0x2c) = puVar17[0x16];
          *(undefined8 *)(piVar20 + 0x2e) = uVar14;
          uVar14 = puVar17[0x19];
          *(undefined8 *)(piVar20 + 0x30) = puVar17[0x18];
          *(undefined8 *)(piVar20 + 0x32) = uVar14;
          uVar14 = puVar17[0x1b];
          *(undefined8 *)(piVar20 + 0x34) = puVar17[0x1a];
          *(undefined8 *)(piVar20 + 0x36) = uVar14;
          *(undefined8 *)(piVar20 + 0x38) = puVar17[0x1c];
          param_2 = param_2 + 0x11a;
          if (*(char *)((longlong)puVar2 + 0x19) == '\0') {
            puVar3 = (undefined8 *)puVar2[2];
            if (*(char *)((longlong)puVar3 + 0x19) == '\0') {
              cVar11 = *(char *)((longlong)*puVar3 + 0x19);
              puVar2 = puVar3;
              puVar3 = (undefined8 *)*puVar3;
              while (cVar11 == '\0') {
                cVar11 = *(char *)((longlong)*puVar3 + 0x19);
                puVar2 = puVar3;
                puVar3 = (undefined8 *)*puVar3;
              }
            }
            else {
              cVar11 = *(char *)((longlong)puVar2[1] + 0x19);
              puVar17 = (undefined8 *)puVar2[1];
              puVar3 = puVar2;
              while ((puVar2 = puVar17, cVar11 == '\0' && (puVar3 == (undefined8 *)puVar2[2]))) {
                cVar11 = *(char *)((longlong)puVar2[1] + 0x19);
                puVar17 = (undefined8 *)puVar2[1];
                puVar3 = puVar2;
              }
            }
          }
        }
      }
      else {
        param_2[3] = 0;
      }
    }
    *param_4 = iVar12;
    uVar14 = 0;
  }
  return uVar14;
}

