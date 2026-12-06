
void FUN_180148e5c(longlong param_1,ulonglong param_2)

{
  longlong lVar1;
  int iVar2;
  undefined8 uVar3;
  code *pcVar4;
  
  iVar2 = func_0x000180152db8();
  pcVar4 = FUN_180148ccc;
  if (iVar2 != 0) {
    pcVar4 = FUN_180148d60;
  }
  iVar2 = func_0x000180148e3c(param_1);
  if (iVar2 != 0) {
    iVar2 = func_0x000180148e3c();
    do {
      if ((iVar2 == 0) || (*(int *)(param_1 + 0x38) != 0)) break;
      FUN_18014f2b8(param_1);
      FUN_18014fb88(param_1);
      if ((*(longlong *)(param_1 + 0x50) == 0) && (*(longlong *)(param_1 + 0x58) == 0)) {
        FUN_18014a150(param_1);
      }
      FUN_180148870(param_1);
code_r0x000180148fae:
      if (*(longlong *)(param_1 + 0x58) != 0) {
        lVar1 = *(longlong *)(param_1 + 0x58);
        *(undefined8 *)(param_1 + 0x58) = *(undefined8 *)(lVar1 + 0x30);
        iVar2 = *(int *)(lVar1 + 0x18);
        *(uint *)(lVar1 + 0x38) = *(uint *)(lVar1 + 0x38) & 0xfffffffb;
        if (iVar2 < 10) {
          if (iVar2 != 9) {
            if (iVar2 == 1) {
              FUN_1801486e4(param_1);
              goto code_r0x000180148fae;
            }
            if (iVar2 != 2) {
              if (iVar2 == 3) {
                FUN_180149a50(param_1);
                goto code_r0x000180148fae;
              }
              if (iVar2 == 4) {
                FUN_18014ca2c(param_1);
                goto code_r0x000180148fae;
              }
              if (iVar2 != 6) {
                if (iVar2 == 7) {
                  FUN_18014a458(param_1);
                }
                else if (iVar2 == 8) {
                  FUN_18014ca2c(param_1);
                }
                goto code_r0x000180148fae;
              }
            }
          }
          FUN_180149f30(param_1);
          goto code_r0x000180148fae;
        }
        if (iVar2 == 10) {
          FUN_18014cbd4(param_1);
        }
        else if (iVar2 == 0xc) {
          FUN_18014d760(param_1);
        }
        else if (iVar2 == 0xd) {
          FUN_18014f9e0(param_1);
        }
        else if (iVar2 == 0xe) {
          FUN_180151d98(param_1);
        }
        else if (iVar2 == 0xf) {
          FUN_1801524c4(param_1);
        }
        else if (iVar2 == 0x10) {
          FUN_18014d384(param_1);
        }
        goto code_r0x000180148fae;
      }
      FUN_180149fe8(param_1);
      if (((((*(longlong *)(param_1 + 0x78) == 0) && (*(longlong *)(param_1 + 0x50) == 0)) &&
           (*(longlong *)(param_1 + 0x58) == 0)) &&
          ((*(int *)(param_1 + 0x38) == 0 &&
           ((*(int *)(param_1 + 0x10) != 0 ||
            ((longlong *)(param_1 + 0x28) != *(longlong **)(param_1 + 0x28))))))) &&
         ((param_2 & 2) == 0)) {
        uVar3 = 1;
      }
      else {
        uVar3 = 0;
      }
      (*pcVar4)(param_1,uVar3);
      FUN_18014a09c(param_1);
      iVar2 = func_0x000180148e3c(param_1);
    } while ((param_2 & 3) == 0);
    *(undefined4 *)(param_1 + 0x38) = 0;
  }
  return;
}

