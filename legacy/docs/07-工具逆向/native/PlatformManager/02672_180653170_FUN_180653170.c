
undefined8 FUN_180653170(longlong param_1,undefined8 param_2)

{
  longlong *plVar1;
  longlong *plVar2;
  longlong *plVar3;
  longlong *plVar4;
  
  plVar3 = (longlong *)(param_1 + 0xd8);
  if (0xf < *(ulonglong *)(param_1 + 0xf0)) {
    plVar3 = (longlong *)*plVar3;
  }
  plVar1 = (longlong *)(param_1 + 0x78);
  if (0xf < *(ulonglong *)(param_1 + 0x90)) {
    plVar1 = (longlong *)*plVar1;
  }
  plVar2 = (longlong *)(param_1 + 0x98);
  if (0xf < *(ulonglong *)(param_1 + 0xb0)) {
    plVar2 = (longlong *)*plVar2;
  }
  plVar4 = (longlong *)(param_1 + 0xb8);
  if (0xf < *(ulonglong *)(param_1 + 0xd0)) {
    plVar4 = (longlong *)*plVar4;
  }
  FUN_180652f50(param_2,*(undefined4 *)(param_1 + 0x1a0),*(undefined4 *)(param_1 + 0x50),plVar4,
                plVar2,plVar1,plVar3,&UNK_1807e5964,0);
  return param_2;
}

