
void FUN_1801e7d80(longlong *param_1)

{
  undefined4 uVar1;
  undefined4 uVar2;
  undefined4 uVar3;
  undefined4 uVar4;
  undefined8 uVar5;
  undefined8 uVar6;
  undefined8 uVar7;
  undefined8 uVar8;
  undefined8 *puVar9;
  undefined8 *puVar10;
  undefined8 *puVar11;
  undefined8 *puVar12;
  longlong lVar13;
  undefined4 local_1c8;
  undefined4 uStack_1c4;
  undefined4 uStack_1c0;
  undefined4 uStack_1bc;
  undefined8 local_1b8;
  HANDLE pvStack_1b0;
  HANDLE local_178;
  
  if ((undefined8 *)*param_1 != (undefined8 *)0x0) {
    lVar13 = 3;
    puVar9 = (undefined8 *)*param_1;
    puVar10 = &local_1b8;
    do {
      puVar12 = puVar10;
      puVar11 = puVar9;
      uVar5 = puVar11[1];
      uVar6 = puVar11[2];
      uVar7 = puVar11[3];
      *puVar12 = *puVar11;
      puVar12[1] = uVar5;
      uVar5 = puVar11[4];
      uVar8 = puVar11[5];
      puVar12[2] = uVar6;
      puVar12[3] = uVar7;
      uVar6 = puVar11[6];
      uVar7 = puVar11[7];
      puVar12[4] = uVar5;
      puVar12[5] = uVar8;
      uVar5 = puVar11[8];
      uVar8 = puVar11[9];
      puVar12[6] = uVar6;
      puVar12[7] = uVar7;
      uVar6 = puVar11[10];
      uVar7 = puVar11[0xb];
      puVar12[8] = uVar5;
      puVar12[9] = uVar8;
      uVar5 = puVar11[0xc];
      uVar8 = puVar11[0xd];
      puVar12[10] = uVar6;
      puVar12[0xb] = uVar7;
      uVar6 = puVar11[0xe];
      uVar7 = puVar11[0xf];
      puVar12[0xc] = uVar5;
      puVar12[0xd] = uVar8;
      puVar12[0xe] = uVar6;
      puVar12[0xf] = uVar7;
      lVar13 = lVar13 + -1;
      puVar9 = puVar11 + 0x10;
      puVar10 = puVar12 + 0x10;
    } while (lVar13 != 0);
    uVar5 = puVar11[0x11];
    uVar1 = *(undefined4 *)(puVar11 + 0x12);
    uVar2 = *(undefined4 *)((longlong)puVar11 + 0x94);
    uVar3 = *(undefined4 *)(puVar11 + 0x13);
    uVar4 = *(undefined4 *)((longlong)puVar11 + 0x9c);
    puVar12[0x10] = puVar11[0x10];
    puVar12[0x11] = uVar5;
    uVar5 = puVar11[0x14];
    uVar6 = puVar11[0x15];
    *(undefined4 *)(puVar12 + 0x12) = uVar1;
    *(undefined4 *)((longlong)puVar12 + 0x94) = uVar2;
    *(undefined4 *)(puVar12 + 0x13) = uVar3;
    *(undefined4 *)((longlong)puVar12 + 0x9c) = uVar4;
    puVar12[0x14] = uVar5;
    puVar12[0x15] = uVar6;
    local_1c8 = (undefined4)*param_1;
    uStack_1c4 = *(undefined4 *)((longlong)param_1 + 4);
    uStack_1c0 = (undefined4)param_1[1];
    uStack_1bc = *(undefined4 *)((longlong)param_1 + 0xc);
    FUN_1801e7fa0(&local_1c8);
    if (local_178 != (HANDLE)0x0) {
      CloseHandle(local_178);
    }
    if (pvStack_1b0 != (HANDLE)0x0) {
      CloseHandle(pvStack_1b0);
    }
  }
  return;
}

