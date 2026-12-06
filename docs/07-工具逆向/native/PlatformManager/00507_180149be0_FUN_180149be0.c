
void FUN_180149be0(undefined8 param_1,longlong param_2)

{
  longlong *plVar1;
  undefined8 *puVar2;
  undefined8 *puVar3;
  undefined8 *puVar4;
  int iVar5;
  undefined4 uVar6;
  int iVar7;
  undefined4 *puVar8;
  longlong lVar9;
  undefined4 *puVar10;
  undefined8 uVar11;
  undefined4 *puVar12;
  
  iVar7 = 0;
  puVar12 = (undefined4 *)0x0;
  uVar11 = 0;
  if (*(longlong *)(param_2 + 0x60) != 0) {
    func_0x00018074608e();
    *(undefined8 *)(param_2 + 0x60) = 0;
  }
  if (*(int *)(param_2 + 0x88) == 0) {
    for (lVar9 = *(longlong *)(param_2 + 0x80); lVar9 != 0; lVar9 = *(longlong *)(lVar9 + 0x28)) {
      iVar7 = iVar7 + 0x30 + (*(int *)(lVar9 + 0x10) + 3U & 0xfffffffc);
      if (*(longlong *)(lVar9 + 0x18) != 0) {
        iVar5 = FUN_180152a08(*(longlong *)(lVar9 + 0x18),0xffffffffffffffff,0,0);
        if (iVar5 == 0) {
          uVar6 = GetLastError();
          FUN_180148494(param_1,uVar6);
          uVar11 = 0xffffffff;
          puVar12 = (undefined4 *)0x0;
          goto code_r0x000180149da6;
        }
        iVar7 = iVar7 + (iVar5 + 3U & 0xfffffffc);
      }
    }
    puVar12 = (undefined4 *)func_0x000180746094((longlong)iVar7);
    if (puVar12 == (undefined4 *)0x0) {
      FUN_180148670(param_1,0x1a);
      uVar11 = 0xffffffff;
    }
    else {
      puVar10 = *(undefined4 **)(param_2 + 0x80);
      puVar8 = puVar12;
      if (puVar10 != (undefined4 *)0x0) {
        while( true ) {
          plVar1 = (longlong *)(puVar8 + 4);
          puVar2 = (undefined8 *)(puVar8 + 10);
          puVar8[1] = puVar10[1];
          puVar8[2] = puVar10[2];
          puVar8[3] = puVar10[3];
          *puVar8 = *puVar10;
          lVar9 = *(longlong *)(puVar10 + 4);
          *puVar2 = 0;
          *plVar1 = lVar9;
          puVar3 = (undefined8 *)(puVar8 + 6);
          *puVar3 = 0;
          puVar4 = (undefined8 *)(puVar8 + 8);
          *puVar4 = 0;
          puVar8 = puVar8 + 0xc;
          if (*plVar1 != 0) {
            func_0x000180746604(puVar8,*(undefined8 *)(puVar10 + 8));
            *puVar4 = puVar8;
            puVar8 = (undefined4 *)((longlong)puVar8 + (*plVar1 + 3U & 0xfffffffffffffffc));
          }
          if (*(longlong *)(puVar10 + 6) != 0) {
            FUN_180152a08(*(longlong *)(puVar10 + 6),0xffffffffffffffff,0,0);
            iVar7 = FUN_180152a08(*(undefined8 *)(puVar10 + 6),0xffffffffffffffff,puVar8);
            *puVar3 = puVar8;
            puVar8 = (undefined4 *)
                     ((longlong)puVar8 + ((longlong)(iVar7 + 3) & 0xfffffffffffffffcU));
          }
          puVar10 = *(undefined4 **)(puVar10 + 10);
          if (puVar10 == (undefined4 *)0x0) break;
          *puVar2 = puVar8;
        }
      }
    }
  }
  else {
    uVar6 = func_0x000180149b6c();
    FUN_180148670(param_1,uVar6);
    uVar11 = 0xffffffff;
  }
  if (*(longlong *)(param_2 + 0x80) != 0) {
    FreeAddrInfoW();
    *(undefined8 *)(param_2 + 0x80) = 0;
  }
code_r0x000180149da6:
  **(undefined8 **)(param_2 + 0x18) = *(undefined8 *)(param_2 + 0x10);
  *(undefined8 *)(*(longlong *)(param_2 + 0x10) + 8) = *(undefined8 *)(param_2 + 0x18);
                    /* WARNING: Could not recover jumptable at 0x000180149dde. Too many branches */
                    /* WARNING: Treating indirect jump as call */
  (**(code **)(param_2 + 0x58))(param_2,uVar11,puVar12);
  return;
}

