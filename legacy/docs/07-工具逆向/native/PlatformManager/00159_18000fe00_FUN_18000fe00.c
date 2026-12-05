
undefined8 FUN_18000fe00(int *param_1,uint param_2,int *param_3)

{
  uint *puVar1;
  int iVar2;
  undefined8 uVar3;
  int iVar4;
  longlong lVar5;
  
  if ((int)param_2 < 1) {
    func_0x000180012004(param_3);
  }
  else {
    if (*param_1 * 0x1c <= (int)param_2) {
      uVar3 = FUN_18000dce4(param_1,param_3);
      return uVar3;
    }
    uVar3 = FUN_18000dce4(param_1,param_3);
    if ((int)uVar3 != 0) {
      return uVar3;
    }
    iVar2 = (int)param_2 / 0x1c;
    iVar4 = (uint)(param_2 != iVar2 * 0x1c) + iVar2;
    if (iVar4 < *param_3) {
      lVar5 = (longlong)iVar4 << 2;
      do {
        iVar4 = iVar4 + 1;
        *(undefined4 *)(lVar5 + *(longlong *)(param_3 + 4)) = 0;
        lVar5 = lVar5 + 4;
      } while (iVar4 < *param_3);
    }
    puVar1 = (uint *)(*(longlong *)(param_3 + 4) + (longlong)iVar2 * 4);
    *puVar1 = *puVar1 & (1 << ((char)param_2 + (char)(param_2 / 0x1c) * -0x1c & 0x1fU)) - 1U;
    func_0x00018000db28(param_3);
  }
  return 0;
}

