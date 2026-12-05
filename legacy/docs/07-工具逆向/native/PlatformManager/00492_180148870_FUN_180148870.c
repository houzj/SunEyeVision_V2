
void FUN_180148870(longlong param_1)

{
  int iVar1;
  longlong *plVar2;
  longlong lVar3;
  longlong *plVar4;
  longlong *plVar5;
  
  if (*(longlong *)(param_1 + 0x50) != 0) {
    plVar2 = *(longlong **)(*(longlong *)(param_1 + 0x50) + 0x48);
    *(undefined8 *)(param_1 + 0x50) = 0;
    plVar5 = plVar2;
    while (plVar4 = plVar5, plVar4 != (longlong *)0x0) {
      iVar1 = (int)plVar4[1];
      plVar5 = (longlong *)0x0;
      if ((longlong *)plVar4[9] != plVar2) {
        plVar5 = (longlong *)plVar4[9];
      }
      if (iVar1 < 10) {
        if (iVar1 == 9) {
          lVar3 = *plVar4;
          if (*(int *)(lVar3 + 0x18) == 7) {
            FUN_18014b6d8(param_1,lVar3,plVar4);
          }
          else if (*(int *)(lVar3 + 0x18) == 0xc) {
            FUN_18014eaf8(param_1,lVar3,plVar4);
          }
          else if (*(int *)(lVar3 + 0x18) == 0xe) {
            func_0x000180151ea0(param_1,lVar3,plVar4);
          }
        }
        else if (iVar1 == 2) {
          lVar3 = plVar4[0xb];
          if (*(int *)(lVar3 + 0x18) == 7) {
            FUN_18014b7b0(param_1,lVar3,plVar4);
          }
          else if (*(int *)(lVar3 + 0x18) == 0xc) {
            FUN_18014ec2c(param_1,lVar3,plVar4);
          }
          else if (*(int *)(lVar3 + 0x18) == 0xe) {
            func_0x000180151ea0(param_1,lVar3,plVar4);
          }
        }
        else if (iVar1 == 3) {
          lVar3 = plVar4[0xc];
          if (*(int *)(lVar3 + 0x18) == 7) {
            FUN_18014b56c(param_1,lVar3,plVar4);
          }
          else if (*(int *)(lVar3 + 0x18) == 0xc) {
            FUN_18014e9d0(param_1,lVar3,plVar4);
          }
          else if (*(int *)(lVar3 + 0x18) == 0xe) {
            FUN_180151c38(param_1,lVar3,plVar4);
          }
        }
        else if (iVar1 == 4) {
          FUN_18014c174(param_1,plVar4[10],plVar4);
        }
        else if (iVar1 == 5) {
          FUN_180152918(param_1,plVar4[10],plVar4);
        }
        else if (iVar1 == 6) {
          FUN_180149b24(param_1);
        }
        else if (iVar1 == 7) {
          FUN_18014f284(param_1);
        }
        else if (iVar1 == 8) {
          FUN_180149be0(param_1);
        }
      }
      else if (iVar1 == 10) {
        FUN_180149668(param_1,plVar4,*plVar4);
      }
      else if (iVar1 == 0xb) {
        func_0x00018014ca04(param_1,*plVar4,plVar4);
      }
      else if (iVar1 == 0xc) {
        FUN_18014ca64(param_1,*plVar4);
      }
      else if (iVar1 == 0xd) {
        lVar3 = *plVar4;
        if (*(int *)(lVar3 + 0x18) == 7) {
          FUN_18014be60(param_1,lVar3,plVar4);
        }
        else if (*(int *)(lVar3 + 0x18) == 0xc) {
          FUN_18014e6c0(param_1,lVar3,plVar4);
        }
        else if (*(int *)(lVar3 + 0x18) == 0xe) {
          func_0x000180152448(param_1,lVar3,plVar4);
        }
      }
      else if (iVar1 == 0xe) {
        FUN_180152684(param_1,*plVar4,plVar4);
      }
      else if (iVar1 == 0xf) {
        func_0x00018014883c(param_1,*plVar4,plVar4);
      }
      else if (iVar1 == 0x10) {
        FUN_18014d2d4(param_1,*plVar4,plVar4);
      }
    }
  }
  return;
}

