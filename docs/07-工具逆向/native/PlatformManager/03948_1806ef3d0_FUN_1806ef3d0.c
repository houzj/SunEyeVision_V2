
void FUN_1806ef3d0(longlong *param_1,longlong param_2,longlong param_3,longlong param_4)

{
  undefined8 *puVar1;
  longlong *plVar2;
  longlong lVar3;
  ulonglong uVar4;
  
  if (*(longlong *)(param_4 + 0x50) != param_1[1]) {
    FUN_1806ebf50(param_1[1],param_4,&UNK_180768e98,&UNK_180768940);
  }
  if (*(int *)(param_4 + 0x40) == 3) {
    FUN_1806ebf50(param_1[1],param_4,&UNK_180768e98,&UNK_180768978);
  }
  if (*(int *)(&UNK_180762cf0 + (longlong)*(int *)(param_4 + 0x3c) * 4) != 10) {
    FUN_1806ec040(param_1[1],param_4,&UNK_180768e98,10);
  }
  if (*(char *)(param_4 + 0x44) != '\0') {
    FUN_180733e40(*(int *)((longlong)param_1 + 0x34) + param_2,*(undefined4 *)(param_4 + 0x38),
                  *(undefined1 *)(param_4 + 0x3c),param_4,param_3);
    return;
  }
  if (*(longlong *)(param_4 + 0x58) != 0) {
    (**(code **)(*param_1 + 0x40))();
    if (param_3 == 0) {
      return;
    }
    plVar2 = (longlong *)func_0x0001806e6830(param_1,param_2,param_4);
    *plVar2 = param_3;
    *(undefined4 *)
     (*(int *)((longlong)param_1 + 0x2c) + param_2 +
     (longlong)
     (int)((*(longlong *)(param_4 + 0x58) -
           *(longlong *)(*(longlong *)(*(longlong *)(param_4 + 0x58) + 0x10) + 0x40)) / 0x30) * 4) =
         *(undefined4 *)(param_4 + 0x38);
    return;
  }
  if (param_3 == 0) {
    func_0x0001806e8690();
  }
  else {
    func_0x0001806ec240(param_1,param_2,param_4);
  }
  plVar2 = (longlong *)func_0x0001806e6830(param_1,param_2,param_4);
  lVar3 = (longlong)(int)param_1[7];
  if ((int)param_1[7] != -1) {
    if ((int)param_1[6] == -1) {
      if ((*(byte *)(lVar3 + param_2) & 1) == 0) {
        uVar4 = *(ulonglong *)(lVar3 + param_2) & 0xfffffffffffffffe;
      }
      else {
        uVar4 = *(ulonglong *)((*(ulonglong *)(lVar3 + param_2) & 0xfffffffffffffffe) + 8);
      }
    }
    else {
      uVar4 = *(ulonglong *)(lVar3 + param_2);
    }
    if (uVar4 != 0) goto code_r0x0001806ef55e;
  }
  puVar1 = (undefined8 *)*plVar2;
  if (puVar1 != (undefined8 *)0x0) {
    (**(code **)*puVar1)(puVar1,1);
  }
code_r0x0001806ef55e:
  *plVar2 = param_3;
  return;
}

