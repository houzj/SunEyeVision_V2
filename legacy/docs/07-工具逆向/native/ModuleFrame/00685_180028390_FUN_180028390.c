
void FUN_180028390(longlong *param_1)

{
  byte bVar1;
  ulonglong uVar2;
  ulonglong uVar3;
  
  FUN_180026020();
  uVar2 = 0;
  *(undefined2 *)(param_1 + 10) = 0;
  uVar3 = uVar2;
  do {
    uVar3 = uVar3 + 1;
    bVar1 = (byte)uVar2;
    uVar2 = uVar2 + 8;
    *(ushort *)(param_1 + 10) =
         *(ushort *)(param_1 + 10) | (ushort)*(byte *)(param_1[2] + -1 + uVar3) << (bVar1 & 0x1f);
  } while (uVar2 < 0x10);
  if ((*(ushort *)(param_1 + 10) & 0x8000) != 0) {
    *(undefined1 *)((longlong)param_1 + 0x52) = 0;
    *(undefined1 *)((longlong)param_1 + 0x52) = *(undefined1 *)(param_1[2] + 2);
    *(undefined1 *)((longlong)param_1 + 0x53) = 0;
    *(undefined1 *)((longlong)param_1 + 0x53) = *(undefined1 *)(param_1[2] + 3);
                    /* WARNING: Could not recover jumptable at 0x000180028403. Too many branches */
                    /* WARNING: Treating indirect jump as call */
    (**(code **)(*param_1 + 0x20))(param_1);
    return;
  }
  FUN_180026c50(param_1 + 0xb,param_1[2] + 2);
                    /* WARNING: Could not recover jumptable at 0x000180028423. Too many branches */
                    /* WARNING: Treating indirect jump as call */
  (**(code **)(*param_1 + 0x20))(param_1);
  return;
}

