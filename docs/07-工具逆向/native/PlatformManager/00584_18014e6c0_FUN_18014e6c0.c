
void FUN_18014e6c0(longlong param_1,longlong param_2,longlong param_3)

{
  int *piVar1;
  uint uVar2;
  int iVar3;
  uint *puVar4;
  undefined8 uVar5;
  bool bVar6;
  uint auStackX_10 [2];
  undefined4 auStackX_18 [2];
  uint uStack_48;
  uint uStack_44;
  undefined8 uStack_40;
  undefined8 uStack_38;
  undefined8 uStack_30;
  undefined1 auStack_28 [16];
  
  *(uint *)(param_2 + 0x38) = *(uint *)(param_2 + 0x38) & 0xfffdffff;
  uVar2 = *(uint *)(param_2 + 0x38);
  if (*(int *)(param_3 + 0x20) < 0) {
    if (((uVar2 & 0x100) != 0) || ((uVar2 & 0x80000) == 0)) {
      piVar1 = (int *)(param_2 + 100);
      *piVar1 = *piVar1 + -1;
      *(uint *)(param_2 + 0x38) = uVar2 & 0xfffffeff;
      if ((*piVar1 == 0) &&
         ((((uVar2 & 1) == 0 && ((uVar2 & 0x40) != 0)) &&
          (*(uint *)(param_2 + 0x38) = uVar2 & 0xfffffebf, (uVar2 & 0x20) != 0)))) {
        piVar1 = (int *)(*(longlong *)(param_2 + 0x10) + 0x10);
        *piVar1 = *piVar1 + -1;
      }
      if ((*(uint *)(param_2 + 0x38) & 0x80000) == 0) {
        puVar4 = (uint *)(param_2 + 0xe8);
      }
      else {
        puVar4 = (uint *)func_0x00018014847c(&uStack_38,0,0);
      }
      uStack_48 = *puVar4;
      uStack_44 = puVar4[1];
      uStack_40 = *(undefined8 *)(puVar4 + 2);
      iVar3 = func_0x000180152f74(*(undefined4 *)(param_3 + 0x20));
      if (iVar3 == 0x2745) {
        func_0x000180148488(param_1,0xd);
      }
      else {
        FUN_180148494(param_1,iVar3);
      }
      uStack_38 = CONCAT44(uStack_44,uStack_48);
      uStack_30 = uStack_40;
      (**(code **)(param_2 + 0x50))(param_2,0xffffffffffffffff,&uStack_38);
    }
  }
  else {
    if ((uVar2 & 0x80000) != 0) goto code_r0x00018014e8a3;
    if (*(longlong *)(param_3 + 0x28) == 0) {
      if ((uVar2 & 0x100) != 0) {
        piVar1 = (int *)(param_2 + 100);
        *piVar1 = *piVar1 + -1;
        *(uint *)(param_2 + 0x38) = uVar2 & 0xfffffeff;
        if ((((*piVar1 == 0) && ((uVar2 & 1) == 0)) && ((uVar2 & 0x40) != 0)) &&
           (*(uint *)(param_2 + 0x38) = uVar2 & 0xfffffebf, (uVar2 & 0x20) != 0)) {
          piVar1 = (int *)(*(longlong *)(param_2 + 0x10) + 0x10);
          *piVar1 = *piVar1 + -1;
        }
      }
      *(uint *)(param_2 + 0x38) = *(uint *)(param_2 + 0x38) & 0xffff7fff;
      func_0x000180148488(param_1,1);
      uStack_40 = 0;
      uStack_48 = 0;
      uStack_38 = *(undefined8 *)(param_2 + 0xe8);
      uStack_30 = *(undefined8 *)(param_2 + 0xf0);
code_r0x00018014e96a:
      uVar5 = 0xffffffffffffffff;
code_r0x00018014e96e:
      (**(code **)(param_2 + 0x50))(param_2,uVar5,&uStack_38);
    }
    else {
      uStack_38 = *(undefined8 *)(param_2 + 0xe8);
      uStack_30 = *(undefined8 *)(param_2 + 0xf0);
      (**(code **)(param_2 + 0x50))(param_2,*(longlong *)(param_3 + 0x28),&uStack_38);
      bVar6 = *(ulonglong *)(param_3 + 0x28) < (ulonglong)*(uint *)(param_2 + 0xe8);
      while (!bVar6) {
code_r0x00018014e8a3:
        if ((*(uint *)(param_2 + 0x38) & 0x100) == 0) break;
        puVar4 = (uint *)(**(code **)(param_2 + 0x48))(auStack_28,param_2,0x10000);
        uStack_48 = *puVar4;
        uStack_44 = puVar4[1];
        uStack_40 = *(undefined8 *)(puVar4 + 2);
        auStackX_18[0] = 0;
        iVar3 = WSARecv(*(undefined8 *)(param_2 + 0xd8),&uStack_48,1,auStackX_10,auStackX_18,0,0);
        if (iVar3 == -1) {
          iVar3 = WSAGetLastError();
          if (iVar3 == 0x2733) {
            FUN_180148494(param_1,0x2733);
            uVar5 = 0;
            uStack_38 = CONCAT44(uStack_44,uStack_48);
            uStack_30 = uStack_40;
            goto code_r0x00018014e96e;
          }
          *(uint *)(param_2 + 0x38) = *(uint *)(param_2 + 0x38) & 0xfffffeff;
          piVar1 = (int *)(param_2 + 100);
          *piVar1 = *piVar1 + -1;
          uVar2 = *(uint *)(param_2 + 0x38);
          if (((*piVar1 == 0) && ((uVar2 & 1) == 0)) &&
             (((uVar2 & 0x40) != 0 &&
              (*(uint *)(param_2 + 0x38) = uVar2 & 0xffffffbf, (uVar2 & 0x20) != 0)))) {
            piVar1 = (int *)(*(longlong *)(param_2 + 0x10) + 0x10);
            *piVar1 = *piVar1 + -1;
          }
          if (iVar3 == 0x2745) {
            func_0x000180148488(param_1,0xd);
          }
          else {
            FUN_180148494(param_1);
          }
          uStack_38 = CONCAT44(uStack_44,uStack_48);
          uStack_30 = uStack_40;
          goto code_r0x00018014e96a;
        }
        if (auStackX_10[0] == 0) {
          *(uint *)(param_2 + 0x38) = *(uint *)(param_2 + 0x38) & 0xffff7eff;
          piVar1 = (int *)(param_2 + 100);
          *piVar1 = *piVar1 + -1;
          uVar2 = *(uint *)(param_2 + 0x38);
          if (((*piVar1 == 0) && ((uVar2 & 1) == 0)) &&
             (((uVar2 & 0x40) != 0 &&
              (*(uint *)(param_2 + 0x38) = uVar2 & 0xffffffbf, (uVar2 & 0x20) != 0)))) {
            piVar1 = (int *)(*(longlong *)(param_2 + 0x10) + 0x10);
            *piVar1 = *piVar1 + -1;
          }
          func_0x000180148488(param_1,1);
          uStack_38 = CONCAT44(uStack_44,uStack_48);
          uStack_30 = uStack_40;
          goto code_r0x00018014e96a;
        }
        uStack_38 = CONCAT44(uStack_44,uStack_48);
        uStack_30 = uStack_40;
        (**(code **)(param_2 + 0x50))(param_2,auStackX_10[0],&uStack_38);
        bVar6 = auStackX_10[0] < uStack_48;
      }
    }
    if (((*(uint *)(param_2 + 0x38) & 0x100) != 0) && ((*(uint *)(param_2 + 0x38) & 0x20000) == 0))
    {
      FUN_18014de18(param_1,param_2);
    }
  }
  uVar2 = *(uint *)(param_2 + 0x38);
  *(int *)(param_2 + 0x60) = *(int *)(param_2 + 0x60) + -1;
  if ((((uVar2 & 1) != 0) && (*(int *)(param_2 + 0x60) == 0)) && ((uVar2 & 4) == 0)) {
    *(uint *)(param_2 + 0x38) = uVar2 | 4;
    *(undefined8 *)(param_2 + 0x30) = *(undefined8 *)(param_1 + 0x58);
    *(longlong *)(param_1 + 0x58) = param_2;
  }
  return;
}

