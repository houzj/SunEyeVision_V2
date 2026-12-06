
/* WARNING: Type propagation algorithm not settling */
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_180152684(longlong param_1,longlong param_2,longlong param_3)

{
  uint uVar1;
  int iVar2;
  undefined4 uVar3;
  undefined8 *puVar4;
  undefined4 *puVar5;
  ulonglong uVar6;
  undefined1 *puVar7;
  undefined1 auStack_138 [32];
  uint *puStack_118;
  undefined1 *puStack_110;
  uint *puStack_108;
  undefined8 uStack_100;
  undefined8 uStack_f8;
  undefined8 uStack_e8;
  undefined8 uStack_e0;
  uint auStack_d8 [4];
  undefined4 uStack_c8;
  undefined4 uStack_c4;
  undefined4 uStack_c0;
  undefined4 uStack_bc;
  undefined1 auStack_b8 [128];
  ulonglong uStack_38;
  
  uStack_38 = _DAT_1808559e0 ^ (ulonglong)auStack_138;
  *(uint *)(param_2 + 0x38) = *(uint *)(param_2 + 0x38) & 0xfffdffff;
  if (*(int *)(param_3 + 0x20) < 0) {
    iVar2 = func_0x000180152f74();
    if (iVar2 == 0x2738) goto code_r0x000180152736;
    if ((iVar2 != 0x2746) && (iVar2 != 0x2744)) {
      if ((*(uint *)(param_2 + 0x38) & 0x100) == 0) goto code_r0x0001801528d8;
      FUN_180148494(param_1,iVar2);
      func_0x0001801486c8(param_2);
      if ((*(uint *)(param_2 + 0x38) & 0x80000) == 0) {
        puVar4 = (undefined8 *)(param_2 + 0xa0);
      }
      else {
        puVar4 = (undefined8 *)func_0x00018014847c(&uStack_e8,0,0);
      }
      uStack_c8 = *(undefined4 *)puVar4;
      uStack_c4 = *(undefined4 *)((longlong)puVar4 + 4);
      uStack_c0 = *(undefined4 *)(puVar4 + 1);
      uStack_bc = *(undefined4 *)((longlong)puVar4 + 0xc);
      uStack_e8 = *puVar4;
      uStack_e0 = puVar4[1];
code_r0x0001801528a1:
      puStack_118 = (uint *)((ulonglong)puStack_118 & 0xffffffff00000000);
      puVar7 = (undefined1 *)0x0;
      uVar6 = 0xffffffffffffffff;
      goto code_r0x0001801528ad;
    }
    if ((*(uint *)(param_2 + 0x38) & 0x80000) != 0) goto code_r0x000180152736;
  }
  else {
code_r0x000180152736:
    if ((*(uint *)(param_2 + 0x38) & 0x80000) == 0) {
      uStack_e8 = *(undefined8 *)(param_2 + 0xa0);
      uStack_e0 = *(undefined8 *)(param_2 + 0xa8);
      uVar6 = *(ulonglong *)(param_3 + 0x28);
      puVar7 = (undefined1 *)(param_2 + 0xb0);
      uVar3 = 0;
      if (*(int *)(param_3 + 0x20) < 0) {
        uVar3 = 2;
      }
      puStack_118 = (uint *)CONCAT44(puStack_118._4_4_,uVar3);
    }
    else {
      if ((*(uint *)(param_2 + 0x38) & 0x100) == 0) goto code_r0x0001801528d8;
      puVar5 = (undefined4 *)(**(code **)(param_2 + 0x140))(&uStack_e8,param_2,0x10000);
      uStack_c8 = *puVar5;
      uStack_c4 = puVar5[1];
      uStack_c0 = puVar5[2];
      uStack_bc = puVar5[3];
      func_0x000180746610(auStack_b8,0,0x80);
      uStack_f8 = 0;
      uStack_100 = 0;
      auStack_d8[1] = 0;
      puStack_108 = auStack_d8 + 2;
      puStack_110 = auStack_b8;
      puStack_118 = auStack_d8 + 1;
      auStack_d8[2] = 0x80;
      iVar2 = WSARecvFrom(*(undefined8 *)(param_2 + 0x40),&uStack_c8,1,auStack_d8);
      if (iVar2 == -1) {
        iVar2 = WSAGetLastError();
        if (iVar2 == 0x2738) {
          puStack_118 = (uint *)CONCAT44(puStack_118._4_4_,2);
          uStack_e8 = CONCAT44(uStack_c4,uStack_c8);
          uStack_e0 = CONCAT44(uStack_bc,uStack_c0);
          (**(code **)(param_2 + 0x138))(param_2,auStack_d8[0],&uStack_e8,auStack_b8);
        }
        if (iVar2 != 0x2733) {
          if ((iVar2 != 0x2746) && (iVar2 != 0x2744)) {
            func_0x0001801486c8(param_2);
            FUN_180148494(param_1,iVar2);
            uStack_e8 = CONCAT44(uStack_c4,uStack_c8);
            uStack_e0 = CONCAT44(uStack_bc,uStack_c0);
            goto code_r0x0001801528a1;
          }
          goto code_r0x0001801528bb;
        }
        FUN_180148494(param_1);
        puStack_118 = (uint *)((ulonglong)puStack_118 & 0xffffffff00000000);
        puVar7 = (undefined1 *)0x0;
        uStack_e8 = CONCAT44(uStack_c4,uStack_c8);
        uStack_e0 = CONCAT44(uStack_bc,uStack_c0);
        uVar6 = 0;
      }
      else {
        uVar6 = (ulonglong)auStack_d8[0];
        puStack_118 = (uint *)((ulonglong)puStack_118 & 0xffffffff00000000);
        uStack_e8 = CONCAT44(uStack_c4,uStack_c8);
        uStack_e0 = CONCAT44(uStack_bc,uStack_c0);
        puVar7 = auStack_b8;
      }
    }
code_r0x0001801528ad:
    (**(code **)(param_2 + 0x138))(param_2,uVar6,&uStack_e8,puVar7);
  }
code_r0x0001801528bb:
  if (((*(uint *)(param_2 + 0x38) & 0x100) != 0) && ((*(uint *)(param_2 + 0x38) & 0x20000) == 0)) {
    FUN_180152508(param_1,param_2);
  }
code_r0x0001801528d8:
  uVar1 = *(uint *)(param_2 + 0x38);
  *(int *)(param_2 + 0x48) = *(int *)(param_2 + 0x48) + -1;
  if ((((uVar1 & 1) != 0) && (*(int *)(param_2 + 0x48) == 0)) && ((uVar1 & 4) == 0)) {
    *(uint *)(param_2 + 0x38) = uVar1 | 4;
    *(undefined8 *)(param_2 + 0x30) = *(undefined8 *)(param_1 + 0x58);
    *(longlong *)(param_1 + 0x58) = param_2;
  }
  FUN_180745b60(uStack_38 ^ (ulonglong)auStack_138);
  return;
}

