
void FUN_18017c560(longlong *param_1,longlong param_2)

{
  int iVar1;
  undefined4 uVar2;
  int *piVar3;
  undefined1 *puVar4;
  longlong lVar5;
  void *pvVar6;
  undefined8 uVar7;
  int iVar8;
  uint uVar9;
  int iVar11;
  longlong lVar12;
  ulonglong uVar13;
  int local_res8;
  longlong local_res18;
  ulonglong uVar10;
  
  lVar12 = *param_1;
  *(uint *)(param_2 + 0x10) = *(uint *)(param_2 + 0x10) | 1;
  lVar5 = *(longlong *)(param_2 + 0x18);
  if (lVar5 == DAT_1802b15e8) {
    FUN_180001ac0();
  }
  else if (lVar5 != lVar12) {
    FUN_180006470(lVar5,lVar12,0,0xffffffffffffffff,0xfffffffffffffffe);
  }
  iVar8 = 0;
  iVar11 = 0;
  if (0 < *(int *)((longlong)param_1 + 0x2c)) {
    do {
      piVar3 = *(int **)(param_2 + 0x30);
      if (piVar3 == (int *)0x0) {
LAB_18017c5da:
        FUN_1801a3ee0(param_2 + 0x20,*(int *)(param_2 + 0x2c) + 1);
LAB_18017c5e8:
        **(int **)(param_2 + 0x30) = **(int **)(param_2 + 0x30) + 1;
        uVar7 = FUN_180187710(0,*(undefined8 *)(param_2 + 0x20));
        *(undefined8 *)(*(longlong *)(param_2 + 0x30) + 8 + (longlong)*(int *)(param_2 + 0x28) * 8)
             = uVar7;
        *(int *)(param_2 + 0x28) = *(int *)(param_2 + 0x28) + 1;
      }
      else {
        iVar1 = *(int *)(param_2 + 0x28);
        if (*piVar3 <= iVar1) {
          if (*piVar3 == *(int *)(param_2 + 0x2c)) goto LAB_18017c5da;
          goto LAB_18017c5e8;
        }
        uVar7 = *(undefined8 *)(piVar3 + (longlong)iVar1 * 2 + 2);
        *(int *)(param_2 + 0x28) = iVar1 + 1;
      }
      FUN_18017cd20((longlong)iVar11 * 0x90 + param_1[6],uVar7);
      iVar11 = iVar11 + 1;
    } while (iVar11 < *(int *)((longlong)param_1 + 0x2c));
  }
  iVar11 = 0;
  if (0 < (int)param_1[7]) {
    do {
      piVar3 = *(int **)(param_2 + 0xa8);
      if (piVar3 == (int *)0x0) {
LAB_18017c665:
        FUN_1801a3ee0((undefined8 *)(param_2 + 0x98),*(int *)(param_2 + 0xa4) + 1);
LAB_18017c672:
        **(int **)(param_2 + 0xa8) = **(int **)(param_2 + 0xa8) + 1;
        uVar7 = FUN_180187730(0,*(undefined8 *)(param_2 + 0x98));
        *(undefined8 *)(*(longlong *)(param_2 + 0xa8) + 8 + (longlong)*(int *)(param_2 + 0xa0) * 8)
             = uVar7;
        *(int *)(param_2 + 0xa0) = *(int *)(param_2 + 0xa0) + 1;
      }
      else {
        iVar1 = *(int *)(param_2 + 0xa0);
        if (*piVar3 <= iVar1) {
          if (*piVar3 == *(int *)(param_2 + 0xa4)) goto LAB_18017c665;
          goto LAB_18017c672;
        }
        uVar7 = *(undefined8 *)(piVar3 + (longlong)iVar1 * 2 + 2);
        *(int *)(param_2 + 0xa0) = iVar1 + 1;
      }
      FUN_18017d5d0((longlong)iVar11 * 0x30 + param_1[8],uVar7);
      iVar11 = iVar11 + 1;
    } while (iVar11 < (int)param_1[7]);
  }
  iVar11 = 0;
  if (0 < (int)param_1[9]) {
    do {
      piVar3 = *(int **)(param_2 + 0x60);
      if (piVar3 == (int *)0x0) {
LAB_18017c6e5:
        FUN_1801a3ee0(param_2 + 0x50,*(int *)(param_2 + 0x5c) + 1);
LAB_18017c6f3:
        **(int **)(param_2 + 0x60) = **(int **)(param_2 + 0x60) + 1;
        uVar7 = FUN_1801876c0(0,*(undefined8 *)(param_2 + 0x50));
        *(undefined8 *)(*(longlong *)(param_2 + 0x60) + 8 + (longlong)*(int *)(param_2 + 0x58) * 8)
             = uVar7;
        *(int *)(param_2 + 0x58) = *(int *)(param_2 + 0x58) + 1;
      }
      else {
        iVar1 = *(int *)(param_2 + 0x58);
        if (*piVar3 <= iVar1) {
          if (*piVar3 == *(int *)(param_2 + 0x5c)) goto LAB_18017c6e5;
          goto LAB_18017c6f3;
        }
        uVar7 = *(undefined8 *)(piVar3 + (longlong)iVar1 * 2 + 2);
        *(int *)(param_2 + 0x58) = iVar1 + 1;
      }
      FUN_18017c560((longlong)iVar11 * 0xa8 + param_1[10],uVar7);
      iVar11 = iVar11 + 1;
    } while (iVar11 < (int)param_1[9]);
  }
  iVar11 = 0;
  if (0 < (int)param_1[0xb]) {
    do {
      piVar3 = *(int **)(param_2 + 0x78);
      if (piVar3 == (int *)0x0) {
LAB_18017c765:
        FUN_1801a3ee0(param_2 + 0x68,*(int *)(param_2 + 0x74) + 1);
LAB_18017c773:
        **(int **)(param_2 + 0x78) = **(int **)(param_2 + 0x78) + 1;
        uVar7 = FUN_1801876f0(0,*(undefined8 *)(param_2 + 0x68));
        *(undefined8 *)(*(longlong *)(param_2 + 0x78) + 8 + (longlong)*(int *)(param_2 + 0x70) * 8)
             = uVar7;
        *(int *)(param_2 + 0x70) = *(int *)(param_2 + 0x70) + 1;
      }
      else {
        iVar1 = *(int *)(param_2 + 0x70);
        if (*piVar3 <= iVar1) {
          if (*piVar3 == *(int *)(param_2 + 0x74)) goto LAB_18017c765;
          goto LAB_18017c773;
        }
        uVar7 = *(undefined8 *)(piVar3 + (longlong)iVar1 * 2 + 2);
        *(int *)(param_2 + 0x70) = iVar1 + 1;
      }
      FUN_18017cb20((longlong)iVar11 * 0x38 + param_1[0xc],uVar7);
      iVar11 = iVar11 + 1;
    } while (iVar11 < (int)param_1[0xb]);
  }
  if (0 < (int)param_1[0xd]) {
    lVar12 = 0;
    do {
      piVar3 = *(int **)(param_2 + 0x90);
      if (piVar3 == (int *)0x0) {
LAB_18017c7eb:
        FUN_1801a3ee0((undefined8 *)(param_2 + 0x80),*(int *)(param_2 + 0x8c) + 1);
LAB_18017c7f8:
        **(int **)(param_2 + 0x90) = **(int **)(param_2 + 0x90) + 1;
        lVar5 = FUN_1801876d0(0,*(undefined8 *)(param_2 + 0x80));
        *(longlong *)(*(longlong *)(param_2 + 0x90) + 8 + (longlong)*(int *)(param_2 + 0x88) * 8) =
             lVar5;
        *(int *)(param_2 + 0x88) = *(int *)(param_2 + 0x88) + 1;
      }
      else {
        iVar11 = *(int *)(param_2 + 0x88);
        if (*piVar3 <= iVar11) {
          if (*piVar3 == *(int *)(param_2 + 0x8c)) goto LAB_18017c7eb;
          goto LAB_18017c7f8;
        }
        lVar5 = *(longlong *)(piVar3 + (longlong)iVar11 * 2 + 2);
        *(int *)(param_2 + 0x88) = iVar11 + 1;
      }
      uVar2 = *(undefined4 *)(lVar12 + param_1[0xe]);
      *(uint *)(lVar5 + 0x10) = *(uint *)(lVar5 + 0x10) | 1;
      *(undefined4 *)(lVar5 + 0x18) = uVar2;
      uVar2 = *(undefined4 *)(lVar12 + 4 + param_1[0xe]);
      *(uint *)(lVar5 + 0x10) = *(uint *)(lVar5 + 0x10) | 2;
      *(undefined4 *)(lVar5 + 0x1c) = uVar2;
      iVar8 = iVar8 + 1;
      lVar12 = lVar12 + 8;
    } while (iVar8 < (int)param_1[0xd]);
  }
  iVar8 = 0;
  if (0 < (int)param_1[0xf]) {
    do {
      piVar3 = *(int **)(param_2 + 0x48);
      if (piVar3 == (int *)0x0) {
LAB_18017c87c:
        FUN_1801a3ee0(param_2 + 0x38,*(int *)(param_2 + 0x44) + 1);
LAB_18017c88a:
        **(int **)(param_2 + 0x48) = **(int **)(param_2 + 0x48) + 1;
        uVar7 = FUN_180187710(0,*(undefined8 *)(param_2 + 0x38));
        *(undefined8 *)(*(longlong *)(param_2 + 0x48) + 8 + (longlong)*(int *)(param_2 + 0x40) * 8)
             = uVar7;
        *(int *)(param_2 + 0x40) = *(int *)(param_2 + 0x40) + 1;
      }
      else {
        iVar11 = *(int *)(param_2 + 0x40);
        if (*piVar3 <= iVar11) {
          if (*piVar3 == *(int *)(param_2 + 0x44)) goto LAB_18017c87c;
          goto LAB_18017c88a;
        }
        uVar7 = *(undefined8 *)(piVar3 + (longlong)iVar11 * 2 + 2);
        *(int *)(param_2 + 0x40) = iVar11 + 1;
      }
      FUN_18017cd20((longlong)iVar8 * 0x90 + param_1[0x10],uVar7);
      iVar8 = iVar8 + 1;
    } while (iVar8 < (int)param_1[0xf]);
  }
  uVar10 = 0;
  if (0 < (int)param_1[0x11]) {
    uVar13 = uVar10;
    do {
      piVar3 = *(int **)(param_2 + 200);
      if (piVar3 == (int *)0x0) {
LAB_18017c916:
        FUN_1801a3ee0((undefined8 *)(param_2 + 0xb8),*(int *)(param_2 + 0xc4) + 1);
LAB_18017c923:
        **(int **)(param_2 + 200) = **(int **)(param_2 + 200) + 1;
        lVar12 = FUN_1801876e0(0,*(undefined8 *)(param_2 + 0xb8));
        *(longlong *)(*(longlong *)(param_2 + 200) + 8 + (longlong)*(int *)(param_2 + 0xc0) * 8) =
             lVar12;
        *(int *)(param_2 + 0xc0) = *(int *)(param_2 + 0xc0) + 1;
      }
      else {
        iVar8 = *(int *)(param_2 + 0xc0);
        if (*piVar3 <= iVar8) {
          if (*piVar3 == *(int *)(param_2 + 0xc4)) goto LAB_18017c916;
          goto LAB_18017c923;
        }
        lVar12 = *(longlong *)(piVar3 + (longlong)iVar8 * 2 + 2);
        *(int *)(param_2 + 0xc0) = iVar8 + 1;
      }
      uVar2 = *(undefined4 *)(uVar13 + param_1[0x12]);
      *(uint *)(lVar12 + 0x10) = *(uint *)(lVar12 + 0x10) | 1;
      *(undefined4 *)(lVar12 + 0x18) = uVar2;
      uVar2 = *(undefined4 *)(uVar13 + 4 + param_1[0x12]);
      *(uint *)(lVar12 + 0x10) = *(uint *)(lVar12 + 0x10) | 2;
      *(undefined4 *)(lVar12 + 0x1c) = uVar2;
      uVar9 = (int)uVar10 + 1;
      uVar10 = (ulonglong)uVar9;
      uVar13 = uVar13 + 8;
    } while ((int)uVar9 < (int)param_1[0x11]);
  }
  local_res8 = 0;
  if (0 < (int)param_1[0x13]) {
    local_res18 = 0;
    do {
      uVar7 = *(undefined8 *)(local_res18 + param_1[0x14]);
      piVar3 = *(int **)(param_2 + 0xe0);
      if (piVar3 == (int *)0x0) {
LAB_18017c9e8:
        FUN_1801a3ee0((longlong *)(param_2 + 0xd0),*(int *)(param_2 + 0xdc) + 1);
LAB_18017c9f5:
        **(int **)(param_2 + 0xe0) = **(int **)(param_2 + 0xe0) + 1;
        lVar12 = *(longlong *)(param_2 + 0xd0);
        if (lVar12 == 0) {
          puVar4 = operator_new(0x20);
          if (puVar4 == (undefined1 *)0x0) {
            puVar4 = (undefined1 *)0x0;
          }
          else {
            *(undefined8 *)(puVar4 + 0x18) = 0xf;
            *(undefined8 *)(puVar4 + 0x10) = 0;
            *puVar4 = 0;
          }
        }
        else {
          puVar4 = (undefined1 *)
                   FUN_1801a49f0(lVar12,&std::
                                         basic_string<char,std::char_traits<char>,std::allocator<char>_>
                                         ::RTTI_Type_Descriptor,0x20);
          if (puVar4 == (undefined1 *)0x0) {
            puVar4 = (undefined1 *)0x0;
          }
          else {
            *(undefined8 *)(puVar4 + 0x18) = 0xf;
            *(undefined8 *)(puVar4 + 0x10) = 0;
            *puVar4 = 0;
          }
          FUN_1801a4990(lVar12,puVar4,FUN_1800062c0);
        }
        *(undefined1 **)(*(longlong *)(param_2 + 0xe0) + 8 + (longlong)*(int *)(param_2 + 0xd8) * 8)
             = puVar4;
        *(int *)(param_2 + 0xd8) = *(int *)(param_2 + 0xd8) + 1;
      }
      else {
        iVar8 = *(int *)(param_2 + 0xd8);
        if (*piVar3 <= iVar8) {
          if (*piVar3 == *(int *)(param_2 + 0xdc)) goto LAB_18017c9e8;
          goto LAB_18017c9f5;
        }
        puVar4 = *(undefined1 **)(piVar3 + (longlong)iVar8 * 2 + 2);
        *(int *)(param_2 + 0xd8) = iVar8 + 1;
      }
      FUN_180006470(puVar4,uVar7,0,0xffffffffffffffff);
      local_res8 = local_res8 + 1;
      local_res18 = local_res18 + 8;
    } while (local_res8 < (int)param_1[0x13]);
  }
  uVar7 = 0;
  lVar12 = param_1[4];
  lVar5 = FUN_1801c6f30();
  if (lVar12 != lVar5) {
    lVar12 = param_1[4];
    *(uint *)(param_2 + 0x10) = *(uint *)(param_2 + 0x10) | 0x80;
    if (*(longlong *)(param_2 + 0xb0) == 0) {
      pvVar6 = operator_new(0x50);
      if (pvVar6 != (void *)0x0) {
        uVar7 = FUN_1801b5330(pvVar6);
      }
      *(undefined8 *)(param_2 + 0xb0) = uVar7;
    }
    FUN_1801b9370(*(undefined8 *)(param_2 + 0xb0),lVar12);
  }
  return;
}

