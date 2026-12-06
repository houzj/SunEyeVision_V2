
void FUN_1806e6c30(longlong *param_1,longlong param_2,longlong param_3,undefined1 *param_4)

{
  longlong lVar1;
  int iVar2;
  
  lVar1 = *(longlong *)(param_3 + 0x58);
  if ((lVar1 != 0) &&
     (*(int *)(*(int *)((longlong)param_1 + 0x2c) + param_2 +
              (longlong)(int)((lVar1 - *(longlong *)(*(longlong *)(lVar1 + 0x10) + 0x40)) / 0x30) *
              4) != *(int *)(param_3 + 0x38))) {
    (**(code **)(*param_1 + 0x40))(param_1,param_2);
  }
  lVar1 = *(longlong *)(param_3 + 0x58);
  if (lVar1 == 0) {
    if (*(char *)(param_3 + 0x44) == '\0') {
      lVar1 = param_3 - *(longlong *)(*(longlong *)(param_3 + 0x50) + 0x30);
    }
    else if (*(longlong *)(param_3 + 0x60) == 0) {
      lVar1 = param_3 - *(longlong *)(*(longlong *)(param_3 + 0x30) + 0x88);
    }
    else {
      lVar1 = param_3 - *(longlong *)(*(longlong *)(param_3 + 0x60) + 0x80);
    }
    iVar2 = (int)(lVar1 / 0x90);
  }
  else {
    iVar2 = (int)((lVar1 - *(longlong *)(*(longlong *)(lVar1 + 0x10) + 0x40)) / 0x30) +
            *(int *)(param_1[1] + 0x2c);
  }
  *(undefined1 *)(*(int *)(param_1[4] + (longlong)iVar2 * 4) + param_2) = *param_4;
  lVar1 = *(longlong *)(param_3 + 0x58);
  if (lVar1 == 0) {
    func_0x0001806ec240(param_1,param_2,param_3);
  }
  else {
    *(undefined4 *)
     (*(int *)((longlong)param_1 + 0x2c) + param_2 +
     (longlong)(int)((lVar1 - *(longlong *)(*(longlong *)(lVar1 + 0x10) + 0x40)) / 0x30) * 4) =
         *(undefined4 *)(param_3 + 0x38);
  }
  return;
}

