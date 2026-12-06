
void FUN_18015d6a0(longlong param_1,undefined4 param_2,longlong param_3)

{
  int iVar1;
  undefined4 uVar2;
  
  iVar1 = FUN_18015e740(param_1,*(undefined8 *)(param_1 + 0x58),0x6054b50,4);
  if (iVar1 == 0) {
    iVar1 = FUN_18015e740(param_1,*(undefined8 *)(param_1 + 0x58),0,2);
    if (iVar1 == 0) {
      iVar1 = FUN_18015e740(param_1,*(undefined8 *)(param_1 + 0x58),0,2);
      if (iVar1 == 0) {
        uVar2 = 0xffff;
        if (*(ulonglong *)(param_1 + 0x10158) < 0xffff) {
          uVar2 = *(undefined4 *)(param_1 + 0x10158);
        }
        iVar1 = FUN_18015e740(param_1,*(undefined8 *)(param_1 + 0x58),uVar2,2);
        if (iVar1 == 0) {
          uVar2 = 0xffff;
          if (*(ulonglong *)(param_1 + 0x10158) < 0xffff) {
            uVar2 = *(undefined4 *)(param_1 + 0x10158);
          }
          iVar1 = FUN_18015e740(param_1,*(undefined8 *)(param_1 + 0x58),uVar2,2);
          if (iVar1 == 0) {
            iVar1 = FUN_18015e740(param_1,*(undefined8 *)(param_1 + 0x58),param_2,4);
            if (iVar1 == 0) {
              iVar1 = -1;
              if ((ulonglong)(param_3 - *(longlong *)(param_1 + 0x10150)) < 0xffffffff) {
                iVar1 = (int)param_3 - *(int *)(param_1 + 0x10150);
              }
              FUN_18015e740(param_1,*(undefined8 *)(param_1 + 0x58),iVar1,4);
            }
          }
        }
      }
    }
  }
  return;
}

