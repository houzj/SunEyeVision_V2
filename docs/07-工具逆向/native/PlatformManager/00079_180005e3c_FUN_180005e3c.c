
int FUN_180005e3c(longlong *param_1,longlong *param_2)

{
  int iVar1;
  uint uVar2;
  uint uVar3;
  
  uVar2 = *(uint *)(param_2 + 1);
  if (*(uint *)(param_1 + 1) < *(uint *)(param_2 + 1)) {
    uVar2 = *(uint *)(param_1 + 1);
  }
  iVar1 = FUN_180019990(*param_1,*param_2,uVar2);
  if (iVar1 == 0) {
    uVar2 = *(uint *)(param_1 + 1);
    uVar3 = *(uint *)(param_2 + 1);
    if (uVar2 != uVar3) {
      if (uVar3 < uVar2) {
        if (uVar3 < uVar2) {
          do {
            if (*(char *)((ulonglong)uVar3 + *param_1) != '\0') {
              return 1;
            }
            uVar3 = uVar3 + 1;
          } while (uVar3 < uVar2);
        }
      }
      else if (uVar2 < uVar3) {
        do {
          if (*(char *)((ulonglong)uVar2 + *param_2) != '\0') {
            return -1;
          }
          uVar2 = uVar2 + 1;
        } while (uVar2 < uVar3);
      }
    }
  }
  return iVar1;
}

