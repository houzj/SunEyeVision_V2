
void FUN_18002b250(longlong *param_1,longlong param_2)

{
  byte *pbVar1;
  int iVar2;
  longlong lVar3;
  byte bVar4;
  ulonglong uVar5;
  longlong *plVar6;
  ulonglong uVar7;
  ulonglong uVar8;
  ulonglong uVar9;
  ushort uVar10;
  longlong lVar11;
  
  FUN_180026020();
  uVar7 = 0;
  *(undefined2 *)(param_1 + 10) = 0;
  uVar5 = uVar7;
  uVar9 = uVar7;
  do {
    uVar9 = uVar9 + 1;
    bVar4 = (byte)uVar5;
    uVar5 = uVar5 + 8;
    *(ushort *)(param_1 + 10) =
         *(ushort *)(param_1 + 10) | (ushort)*(byte *)(param_1[2] + -1 + uVar9) << (bVar4 & 0x1f);
  } while (uVar5 < 0x10);
  *(undefined2 *)((longlong)param_1 + 0x52) = 0;
  uVar5 = uVar7;
  uVar9 = uVar7;
  do {
    uVar9 = uVar9 + 1;
    bVar4 = (byte)uVar5;
    uVar5 = uVar5 + 8;
    *(ushort *)((longlong)param_1 + 0x52) =
         *(ushort *)((longlong)param_1 + 0x52) |
         (ushort)*(byte *)(param_1[2] + 1 + uVar9) << (bVar4 & 0x1f);
  } while (uVar5 < 0x10);
  *(undefined2 *)((longlong)param_1 + 0x54) = 0;
  uVar5 = uVar7;
  uVar9 = uVar7;
  do {
    uVar9 = uVar9 + 1;
    bVar4 = (byte)uVar5;
    uVar5 = uVar5 + 8;
    *(ushort *)((longlong)param_1 + 0x54) =
         *(ushort *)((longlong)param_1 + 0x54) |
         (ushort)*(byte *)(param_1[2] + 3 + uVar9) << (bVar4 & 0x1f);
    uVar8 = uVar7;
  } while (uVar5 < 0x10);
  do {
    *(undefined1 *)((longlong)param_1 + uVar8 + 0x56) = 0;
    uVar9 = uVar8 + 1;
    *(undefined1 *)((longlong)param_1 + uVar8 + 0x56) =
         *(undefined1 *)((longlong)((int)uVar8 + 6) + param_1[2]);
    uVar8 = uVar9;
  } while (uVar9 < 8);
  *(undefined2 *)((longlong)param_1 + 0x5e) = 0;
  uVar5 = uVar7;
  uVar9 = uVar7;
  do {
    uVar9 = uVar9 + 1;
    bVar4 = (byte)uVar5;
    uVar5 = uVar5 + 8;
    *(ushort *)((longlong)param_1 + 0x5e) =
         *(ushort *)((longlong)param_1 + 0x5e) |
         (ushort)*(byte *)(param_1[2] + 0xd + uVar9) << (bVar4 & 0x1f);
  } while (uVar5 < 0x10);
  *(undefined4 *)(param_1 + 0xc) = 0;
  uVar5 = uVar7;
  uVar9 = uVar7;
  do {
    uVar9 = uVar9 + 1;
    bVar4 = (byte)uVar5;
    uVar5 = uVar5 + 8;
    *(uint *)(param_1 + 0xc) =
         *(uint *)(param_1 + 0xc) | (uint)*(byte *)(param_1[2] + 0xf + uVar9) << (bVar4 & 0x1f);
  } while (uVar5 < 0x10);
  param_1[0xe] = param_1[0xd];
  FUN_180031010(param_1 + 0xd,param_1[5] + -0x12);
  lVar11 = param_1[0xd];
  iVar2 = (int)param_1[5] + -0x12;
  uVar9 = uVar7;
  if (iVar2 != 0) {
    do {
      *(undefined1 *)(uVar9 + lVar11) = 0;
      uVar5 = uVar9 + 1;
      *(undefined1 *)(uVar9 + lVar11) = *(undefined1 *)((longlong)((int)uVar9 + 0x12) + param_1[2]);
      uVar9 = uVar5;
    } while (uVar5 < (ulonglong)(longlong)iVar2);
  }
  uVar10 = 0;
  lVar11 = param_1[5] + 4;
  uVar5 = uVar7;
  uVar9 = uVar7;
  do {
    pbVar1 = (byte *)((int)lVar11 + param_2 + uVar9);
    uVar9 = uVar9 + 1;
    bVar4 = (byte)uVar5;
    uVar5 = uVar5 + 8;
    uVar10 = uVar10 | (ushort)*pbVar1 << (bVar4 & 0x1f);
  } while (uVar5 < 0x10);
  if (uVar10 == 0x36) {
    *(undefined2 *)(param_1 + 0x10) = 0x36;
    (**(code **)(param_1[0x3c] + 8))(param_1 + 0x3c,lVar11 + param_2);
    lVar3 = param_1[0x3c];
    plVar6 = param_1 + 0x3c;
  }
  else if (uVar10 == 0xbc) {
    *(undefined2 *)(param_1 + 0x10) = 0xbc;
    (**(code **)(param_1[0x20] + 8))(param_1 + 0x20,lVar11 + param_2);
    lVar3 = param_1[0x20];
    plVar6 = param_1 + 0x20;
  }
  else if (uVar10 == 0x221) {
    *(undefined2 *)(param_1 + 0x10) = 0x221;
    (**(code **)(param_1[0x11] + 8))(param_1 + 0x11,lVar11 + param_2);
    lVar3 = param_1[0x11];
    plVar6 = param_1 + 0x11;
  }
  else {
    if (uVar10 != 0x4bc) goto LAB_18002b4eb;
    *(undefined2 *)(param_1 + 0x10) = 0x4bc;
    (**(code **)(param_1[0x2e] + 8))(param_1 + 0x2e,lVar11 + param_2);
    lVar3 = param_1[0x2e];
    plVar6 = param_1 + 0x2e;
  }
  lVar3 = (**(code **)(lVar3 + 0x20))(plVar6);
  lVar11 = lVar11 + lVar3;
LAB_18002b4eb:
  uVar9 = uVar7;
  uVar5 = uVar7;
  do {
    pbVar1 = (byte *)((int)lVar11 + param_2 + uVar9);
    uVar9 = uVar9 + 1;
    bVar4 = (byte)uVar7;
    uVar7 = uVar7 + 8;
    uVar10 = (ushort)uVar5 | (ushort)*pbVar1 << (bVar4 & 0x1f);
    uVar5 = (ulonglong)uVar10;
  } while (uVar7 < 0x10);
  if (uVar10 == 0x207) {
    (**(code **)(param_1[0x48] + 8))(param_1 + 0x48,lVar11 + param_2);
  }
                    /* WARNING: Could not recover jumptable at 0x00018002b554. Too many branches */
                    /* WARNING: Treating indirect jump as call */
  (**(code **)(*param_1 + 0x20))(param_1);
  return;
}

