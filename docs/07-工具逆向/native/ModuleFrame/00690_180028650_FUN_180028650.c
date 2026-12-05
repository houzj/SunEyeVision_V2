
void FUN_180028650(longlong *param_1)

{
  longlong lVar1;
  byte bVar2;
  ulonglong uVar3;
  ulonglong uVar4;
  
  FUN_180026020();
  uVar3 = 0;
  *(undefined4 *)(param_1 + 10) = 0;
  uVar4 = uVar3;
  do {
    lVar1 = param_1[2];
    uVar4 = uVar4 + 1;
    bVar2 = (byte)uVar3;
    uVar3 = uVar3 + 8;
    *(uint *)(param_1 + 10) =
         *(uint *)(param_1 + 10) | (uint)*(byte *)(lVar1 + -1 + uVar4) << (bVar2 & 0x1f);
  } while (uVar3 < 0x20);
  *(undefined1 *)((longlong)param_1 + 0x54) = 0;
  *(undefined1 *)((longlong)param_1 + 0x54) = *(undefined1 *)(lVar1 + 4);
  *(undefined1 *)((longlong)param_1 + 0x55) = 0;
  *(undefined1 *)((longlong)param_1 + 0x55) = *(undefined1 *)(lVar1 + 5);
  FUN_1800269c0(param_1 + 0xb,param_1[2] + 6);
                    /* WARNING: Could not recover jumptable at 0x0001800286bf. Too many branches */
                    /* WARNING: Treating indirect jump as call */
  (**(code **)(*param_1 + 0x20))(param_1);
  return;
}

