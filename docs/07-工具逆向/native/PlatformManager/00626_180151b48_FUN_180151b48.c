
undefined8
FUN_180151b48(longlong param_1,longlong param_2,longlong param_3,undefined8 param_4,
             undefined4 param_5,undefined8 param_6)

{
  int *piVar1;
  longlong *plVar2;
  longlong *plVar3;
  longlong lVar4;
  int iVar5;
  uint uVar6;
  
  *(undefined8 *)(param_2 + 0x20) = 0;
  *(undefined4 *)(param_2 + 8) = 3;
  *(undefined8 *)(param_2 + 0x50) = param_6;
  *(longlong *)(param_2 + 0x60) = param_3;
  *(int *)(param_3 + 0x60) = *(int *)(param_3 + 0x60) + 1;
  *(int *)(param_3 + 200) = *(int *)(param_3 + 200) + 1;
  iVar5 = *(int *)(param_3 + 100);
  *(int *)(param_3 + 100) = iVar5 + 1;
  if (((iVar5 == 0) && (uVar6 = *(uint *)(param_3 + 0x38), (uVar6 & 0x40) == 0)) &&
     (*(uint *)(param_3 + 0x38) = uVar6 | 0x40, (uVar6 & 0x20) != 0)) {
    piVar1 = (int *)(*(longlong *)(param_3 + 0x10) + 0x10);
    *piVar1 = *piVar1 + 1;
  }
  plVar2 = (longlong *)(param_1 + 0x28);
  plVar3 = (longlong *)(param_2 + 0x10);
  lVar4 = *plVar2;
  *plVar3 = lVar4;
  *(longlong **)(lVar4 + 8) = plVar3;
  *(longlong **)(param_2 + 0x18) = plVar2;
  *plVar2 = (longlong)plVar3;
  *(undefined8 *)(param_2 + 0x40) = 0;
  iVar5 = FUN_18015121c(param_3,param_4,param_5,&param_6);
  if (iVar5 == 0) {
    *(undefined8 *)(param_2 + 0x20) = 0;
  }
  else {
    uVar6 = (uint)param_6 & 0xffff | 0x80070000;
    if ((int)(uint)param_6 < 1) {
      uVar6 = (uint)param_6;
    }
    *(longlong *)(param_2 + 0x20) = (longlong)(int)uVar6;
  }
  *(undefined8 *)(param_2 + 0x48) = 0;
  if (*(longlong *)(param_1 + 0x50) == 0) {
    *(longlong *)(param_2 + 0x48) = param_2;
  }
  else {
    *(undefined8 *)(param_2 + 0x48) = *(undefined8 *)(*(longlong *)(param_1 + 0x50) + 0x48);
    *(longlong *)(*(longlong *)(param_1 + 0x50) + 0x48) = param_2;
  }
  *(longlong *)(param_1 + 0x50) = param_2;
  return 0;
}

