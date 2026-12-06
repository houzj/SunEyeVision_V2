
void FUN_18002b8d0(longlong *param_1)

{
  longlong lVar1;
  int iVar2;
  byte bVar3;
  ulonglong uVar4;
  ulonglong uVar5;
  ulonglong uVar6;
  
  FUN_180026020();
  uVar5 = 0;
  *(undefined2 *)(param_1 + 10) = 0;
  uVar4 = uVar5;
  uVar6 = uVar5;
  do {
    uVar6 = uVar6 + 1;
    bVar3 = (byte)uVar4;
    uVar4 = uVar4 + 8;
    *(ushort *)(param_1 + 10) =
         *(ushort *)(param_1 + 10) | (ushort)*(byte *)(param_1[2] + -1 + uVar6) << (bVar3 & 0x1f);
  } while (uVar4 < 0x10);
  *(undefined2 *)((longlong)param_1 + 0x52) = 0;
  uVar4 = uVar5;
  uVar6 = uVar5;
  do {
    lVar1 = param_1[2];
    uVar6 = uVar6 + 1;
    bVar3 = (byte)uVar4;
    uVar4 = uVar4 + 8;
    *(ushort *)((longlong)param_1 + 0x52) =
         *(ushort *)((longlong)param_1 + 0x52) |
         (ushort)*(byte *)(lVar1 + 1 + uVar6) << (bVar3 & 0x1f);
  } while (uVar4 < 0x10);
  *(undefined1 *)((longlong)param_1 + 0x54) = 0;
  *(undefined1 *)((longlong)param_1 + 0x54) = *(undefined1 *)(lVar1 + 4);
  *(undefined1 *)((longlong)param_1 + 0x55) = 0;
  *(undefined1 *)((longlong)param_1 + 0x55) = *(undefined1 *)(lVar1 + 5);
  *(undefined2 *)((longlong)param_1 + 0x56) = 0;
  uVar4 = uVar5;
  uVar6 = uVar5;
  do {
    uVar6 = uVar6 + 1;
    bVar3 = (byte)uVar4;
    uVar4 = uVar4 + 8;
    *(ushort *)((longlong)param_1 + 0x56) =
         *(ushort *)((longlong)param_1 + 0x56) |
         (ushort)*(byte *)(param_1[2] + 5 + uVar6) << (bVar3 & 0x1f);
  } while (uVar4 < 0x10);
  *(undefined4 *)(param_1 + 0xb) = 0;
  uVar4 = uVar5;
  uVar6 = uVar5;
  do {
    uVar6 = uVar6 + 1;
    bVar3 = (byte)uVar4;
    uVar4 = uVar4 + 8;
    *(uint *)(param_1 + 0xb) =
         *(uint *)(param_1 + 0xb) | (uint)*(byte *)(param_1[2] + 7 + uVar6) << (bVar3 & 0x1f);
  } while (uVar4 < 0x20);
  param_1[0xd] = param_1[0xc];
  FUN_180031010(param_1 + 0xc,param_1[5] + -0xc);
  lVar1 = param_1[0xc];
  iVar2 = (int)param_1[5] + -0xc;
  if (iVar2 != 0) {
    do {
      *(undefined1 *)(uVar5 + lVar1) = 0;
      uVar6 = uVar5 + 1;
      *(undefined1 *)(uVar5 + lVar1) = *(undefined1 *)((longlong)((int)uVar5 + 0xc) + param_1[2]);
      uVar5 = uVar6;
    } while (uVar6 < (ulonglong)(longlong)iVar2);
  }
                    /* WARNING: Could not recover jumptable at 0x00018002ba15. Too many branches */
                    /* WARNING: Treating indirect jump as call */
  (**(code **)(*param_1 + 0x20))(param_1);
  return;
}

