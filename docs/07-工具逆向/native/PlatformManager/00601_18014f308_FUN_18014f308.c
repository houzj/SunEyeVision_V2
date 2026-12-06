
void FUN_18014f308(longlong *param_1,longlong param_2)

{
  longlong lVar1;
  longlong lVar2;
  longlong lVar3;
  longlong lVar4;
  
  lVar3 = *(longlong *)(param_2 + 0x50);
  do {
    if ((lVar3 == 0) || (*(int *)(lVar3 + 0x58) != 1)) {
      *(undefined4 *)(*param_1 + 0x58) = 0;
      return;
    }
    lVar1 = *(longlong *)(lVar3 + 0x50);
    lVar2 = *(longlong *)(lVar1 + 0x40);
    if (lVar3 == lVar2) {
      lVar2 = *(longlong *)(lVar1 + 0x48);
      if ((lVar2 != 0) && (*(int *)(lVar2 + 0x58) == 1)) goto code_r0x00018014f350;
      lVar2 = *(longlong *)(lVar3 + 0x48);
      lVar4 = lVar3;
      if (lVar2 == param_2) {
        lVar4 = *(longlong *)(lVar2 + 0x40);
        *(longlong *)(lVar3 + 0x48) = lVar4;
        if (lVar4 != 0) {
          *(longlong *)(*(longlong *)(lVar2 + 0x40) + 0x50) = lVar3;
        }
        lVar4 = *(longlong *)(lVar3 + 0x50);
        *(longlong *)(lVar2 + 0x50) = lVar4;
        if (lVar4 == 0) {
          *param_1 = lVar2;
        }
        else {
          lVar4 = *(longlong *)(lVar3 + 0x50);
          if (lVar3 == *(longlong *)(lVar4 + 0x40)) {
            *(longlong *)(lVar4 + 0x40) = lVar2;
          }
          else {
            *(longlong *)(lVar4 + 0x48) = lVar2;
          }
        }
        *(longlong *)(lVar2 + 0x40) = lVar3;
        *(longlong *)(lVar3 + 0x50) = lVar2;
        lVar4 = param_2;
        param_2 = lVar3;
      }
      *(undefined4 *)(lVar4 + 0x58) = 0;
      lVar3 = *(longlong *)(lVar1 + 0x40);
      *(undefined4 *)(lVar1 + 0x58) = 1;
      lVar2 = *(longlong *)(lVar3 + 0x48);
      *(longlong *)(lVar1 + 0x40) = lVar2;
      if (lVar2 != 0) {
        *(longlong *)(*(longlong *)(lVar3 + 0x48) + 0x50) = lVar1;
      }
      lVar2 = *(longlong *)(lVar1 + 0x50);
      *(longlong *)(lVar3 + 0x50) = lVar2;
      if (lVar2 == 0) {
        *param_1 = lVar3;
      }
      else {
        lVar2 = *(longlong *)(lVar1 + 0x50);
        if (lVar1 == *(longlong *)(lVar2 + 0x40)) {
          *(longlong *)(lVar2 + 0x40) = lVar3;
        }
        else {
          *(longlong *)(lVar2 + 0x48) = lVar3;
        }
      }
      *(longlong *)(lVar3 + 0x48) = lVar1;
code_r0x00018014f4b4:
      *(longlong *)(lVar1 + 0x50) = lVar3;
    }
    else {
      if ((lVar2 == 0) || (*(int *)(lVar2 + 0x58) != 1)) {
        lVar2 = *(longlong *)(lVar3 + 0x40);
        lVar4 = lVar3;
        if (lVar2 == param_2) {
          lVar4 = *(longlong *)(lVar2 + 0x48);
          *(longlong *)(lVar3 + 0x40) = lVar4;
          if (lVar4 != 0) {
            *(longlong *)(*(longlong *)(lVar2 + 0x48) + 0x50) = lVar3;
          }
          lVar4 = *(longlong *)(lVar3 + 0x50);
          *(longlong *)(lVar2 + 0x50) = lVar4;
          if (lVar4 == 0) {
            *param_1 = lVar2;
          }
          else {
            lVar4 = *(longlong *)(lVar3 + 0x50);
            if (lVar3 == *(longlong *)(lVar4 + 0x40)) {
              *(longlong *)(lVar4 + 0x40) = lVar2;
            }
            else {
              *(longlong *)(lVar4 + 0x48) = lVar2;
            }
          }
          *(longlong *)(lVar2 + 0x48) = lVar3;
          *(longlong *)(lVar3 + 0x50) = lVar2;
          lVar4 = param_2;
          param_2 = lVar3;
        }
        *(undefined4 *)(lVar4 + 0x58) = 0;
        lVar3 = *(longlong *)(lVar1 + 0x48);
        *(undefined4 *)(lVar1 + 0x58) = 1;
        lVar2 = *(longlong *)(lVar3 + 0x40);
        *(longlong *)(lVar1 + 0x48) = lVar2;
        if (lVar2 != 0) {
          *(longlong *)(*(longlong *)(lVar3 + 0x40) + 0x50) = lVar1;
        }
        lVar2 = *(longlong *)(lVar1 + 0x50);
        *(longlong *)(lVar3 + 0x50) = lVar2;
        if (lVar2 == 0) {
          *param_1 = lVar3;
        }
        else {
          lVar2 = *(longlong *)(lVar1 + 0x50);
          if (lVar1 == *(longlong *)(lVar2 + 0x40)) {
            *(longlong *)(lVar2 + 0x40) = lVar3;
          }
          else {
            *(longlong *)(lVar2 + 0x48) = lVar3;
          }
        }
        *(longlong *)(lVar3 + 0x40) = lVar1;
        goto code_r0x00018014f4b4;
      }
code_r0x00018014f350:
      *(undefined4 *)(lVar2 + 0x58) = 0;
      *(undefined4 *)(lVar3 + 0x58) = 0;
      *(undefined4 *)(lVar1 + 0x58) = 1;
      param_2 = lVar1;
    }
    lVar3 = *(longlong *)(param_2 + 0x50);
  } while( true );
}

