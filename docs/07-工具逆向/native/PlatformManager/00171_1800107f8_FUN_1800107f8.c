
undefined8 FUN_1800107f8(int *param_1,char *param_2,int param_3)

{
  char cVar1;
  char cVar2;
  longlong lVar3;
  undefined8 uVar4;
  int iVar5;
  
  func_0x000180012004();
  if (param_3 - 2U < 0x3f) {
    cVar1 = *param_2;
    if (cVar1 == '-') {
      param_2 = param_2 + 1;
    }
    func_0x000180012004(param_1);
    for (; cVar2 = *param_2, cVar2 != '\0'; param_2 = param_2 + 1) {
      if (param_3 < 0x24) {
        cVar2 = func_0x0001807466be((int)cVar2);
      }
      iVar5 = 0;
      lVar3 = 0;
      do {
        if (cVar2 == *(char *)(lVar3 + lRam0000000180853570)) break;
        lVar3 = lVar3 + 1;
        iVar5 = iVar5 + 1;
      } while (lVar3 < 0x40);
      if (param_3 <= iVar5) break;
      uVar4 = FUN_180010380(param_1,param_3,param_1);
      if ((int)uVar4 != 0) {
        return uVar4;
      }
      uVar4 = FUN_18000da04(param_1,iVar5,param_1);
      if ((int)uVar4 != 0) {
        return uVar4;
      }
    }
    if (*param_1 != 0) {
      param_1[2] = (uint)(cVar1 == '-');
    }
    uVar4 = 0;
  }
  else {
    uVar4 = 0xfffffffd;
  }
  return uVar4;
}

