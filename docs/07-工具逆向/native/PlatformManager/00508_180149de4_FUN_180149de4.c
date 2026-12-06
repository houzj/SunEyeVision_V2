
void FUN_180149de4(undefined8 *param_1,undefined8 param_2)

{
  int iVar1;
  uint uVar2;
  longlong lVar3;
  uint uVar4;
  
  lVar3 = param_1[2];
  if ((*(byte *)(param_1 + 7) & 1) != 0) {
    return;
  }
  *param_1 = param_2;
  iVar1 = *(int *)(param_1 + 3);
  if (iVar1 < 10) {
    if (iVar1 == 9) {
      func_0x000180149f78();
    }
    else {
      if (iVar1 == 1) {
        func_0x000180148790(lVar3,param_1);
        return;
      }
      if (iVar1 == 2) {
        func_0x00018014a02c();
      }
      else {
        if (iVar1 == 3) {
          FUN_1801499d8(lVar3,param_1);
          return;
        }
        if (iVar1 == 4) {
          func_0x000180148154();
        }
        else {
          if (iVar1 != 6) {
            if (iVar1 == 7) {
              FUN_18014b9c8(lVar3,param_1);
              return;
            }
            if (iVar1 == 8) {
              func_0x00018014ca18(lVar3,param_1);
              return;
            }
            goto code_r0x000180149ea6;
          }
          func_0x00018014a0e0();
        }
      }
    }
  }
  else {
    if (iVar1 == 10) {
      FUN_18014cb40(lVar3,param_1);
      return;
    }
    if (iVar1 == 0xc) {
      FUN_18014ef88(lVar3,param_1);
      return;
    }
    if (iVar1 != 0xd) {
      if (iVar1 == 0xe) {
        FUN_180151d24();
        return;
      }
      if (iVar1 == 0xf) {
        FUN_18015245c(lVar3,param_1);
        return;
      }
      if (iVar1 == 0x10) {
        FUN_18014d320(lVar3,param_1);
        return;
      }
code_r0x000180149ea6:
      func_0x0001807466e8();
      return;
    }
    FUN_18014fae0();
  }
  if (((*(byte *)(param_1 + 7) & 0x40) == 0) || ((*(byte *)(param_1 + 7) & 0x20) == 0)) {
    *(int *)(param_1[2] + 0x10) = *(int *)(param_1[2] + 0x10) + 1;
  }
  uVar2 = *(uint *)(param_1 + 7);
  uVar4 = uVar2 & 0xffffffbf;
  *(uint *)(param_1 + 7) = uVar4 | 1;
  if ((uVar2 & 4) == 0) {
    *(uint *)(param_1 + 7) = uVar4 | 5;
    param_1[6] = *(undefined8 *)(lVar3 + 0x58);
    *(undefined8 **)(lVar3 + 0x58) = param_1;
  }
  return;
}

