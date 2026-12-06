
void FUN_18015dab0(longlong param_1,longlong param_2)

{
  longlong lVar1;
  int iVar2;
  
  lVar1 = *(longlong *)(param_1 + 0x10150);
  iVar2 = FUN_18015e740(param_1,*(undefined8 *)(param_1 + 0x58),0x7064b50,4);
  if (iVar2 == 0) {
    iVar2 = FUN_18015e740(param_1,*(undefined8 *)(param_1 + 0x58),0,4);
    if (iVar2 == 0) {
      iVar2 = FUN_18015e740(param_1,*(undefined8 *)(param_1 + 0x58),param_2 - lVar1,8);
      if (iVar2 == 0) {
        FUN_18015e740(param_1,*(undefined8 *)(param_1 + 0x58),1,4);
      }
    }
  }
  return;
}

