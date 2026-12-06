
void FUN_180151d98(longlong param_1,undefined8 *param_2)

{
  uint uVar1;
  longlong lVar2;
  code *pcVar3;
  
  if (((*(int *)(param_2 + 7) == 0) && (lVar2 = param_2[0x1a], lVar2 != 0)) &&
     (*(int *)(param_2 + 0x19) == 0)) {
    *(int *)((longlong)param_2 + 100) = *(int *)((longlong)param_2 + 100) + -1;
    **(undefined8 **)(lVar2 + 0x18) = *(undefined8 *)(lVar2 + 0x10);
    *(undefined8 *)(*(longlong *)(param_2[0x1a] + 0x10) + 8) = *(undefined8 *)(param_2[0x1a] + 0x18)
    ;
    pcVar3 = *(code **)(param_2[0x1a] + 0x58);
    if (pcVar3 != (code *)0x0) {
      if ((*(byte *)(param_2 + 7) & 1) == 0) {
        (*pcVar3)(param_2[0x1a],0);
      }
      else {
        FUN_180148670(param_1,0x3b);
        (**(code **)(param_2[0x1a] + 0x58))(param_2[0x1a],0xffffffff);
      }
    }
    uVar1 = *(uint *)(param_2 + 7);
    param_2[0x1a] = 0;
    *(int *)(param_2 + 0xc) = *(int *)(param_2 + 0xc) + -1;
    if ((((uVar1 & 1) != 0) && (*(int *)(param_2 + 0xc) == 0)) && ((uVar1 & 4) == 0)) {
      *(uint *)(param_2 + 7) = uVar1 | 4;
      param_2[6] = *(undefined8 *)(param_1 + 0x58);
      *(undefined8 **)(param_1 + 0x58) = param_2;
    }
  }
  else if (((*(byte *)(param_2 + 7) & 1) != 0) && (*(int *)(param_2 + 0xc) == 0)) {
    *(undefined8 *)param_2[5] = param_2[4];
    *(undefined8 *)(param_2[4] + 8) = param_2[5];
    *(int *)(param_2[2] + 0x10) = *(int *)(param_2[2] + 0x10) + -1;
    *(uint *)(param_2 + 7) = *(uint *)(param_2 + 7) | 2;
    if ((code *)*param_2 != (code *)0x0) {
      (*(code *)*param_2)(param_2);
    }
  }
  return;
}

