
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_18014be60(longlong param_1,longlong param_2,longlong param_3)

{
  uint uVar1;
  undefined8 uVar2;
  undefined8 uVar3;
  undefined4 uVar4;
  int iVar5;
  longlong lVar6;
  undefined8 *puVar7;
  undefined1 auStack_368 [32];
  uint *puStack_348;
  undefined8 uStack_340;
  uint uStack_338;
  uint auStack_334 [3];
  undefined8 uStack_328;
  undefined8 uStack_320;
  undefined8 uStack_318;
  undefined8 uStack_310;
  undefined8 uStack_308;
  undefined8 uStack_300;
  undefined8 uStack_2f8;
  undefined8 uStack_2f0;
  undefined1 auStack_2e8 [16];
  uint uStack_2d8;
  undefined8 uStack_2d0;
  undefined1 auStack_2c8 [640];
  ulonglong uStack_48;
  
  uStack_48 = _DAT_1808559e0 ^ (ulonglong)auStack_368;
  *(uint *)(param_2 + 0x38) = *(uint *)(param_2 + 0x38) & 0xfffdffff;
  FUN_18014b8b4(param_2);
  if (*(int *)(param_3 + 0x20) < 0) {
    if ((*(uint *)(param_2 + 0x38) & 0x100) != 0) {
      uStack_318 = CONCAT44(_UNK_1807c48bc,_UNK_1807c48b8);
      uStack_310 = CONCAT44(_UNK_1807c48c4,_UNK_1807c48c0);
      uVar4 = func_0x000180152d20();
      FUN_18014bb80(param_1,param_2,uVar4,&uStack_318);
    }
  }
  else {
    do {
      while( true ) {
        if ((*(uint *)(param_2 + 0x38) & 0x100) == 0) goto code_r0x00018014c128;
        uStack_340 = 0;
        puStack_348 = auStack_334;
        iVar5 = PeekNamedPipe(*(undefined8 *)(param_2 + 0xe0),0,0,0);
        if (iVar5 == 0) goto code_r0x00018014c0e9;
        if (auStack_334[0] == 0) goto code_r0x00018014c10f;
        if (*(int *)(param_2 + 0xd8) == 0) break;
        if (*(longlong *)(param_2 + 400) != 0) {
          if (*(uint *)(param_2 + 400) <= auStack_334[0]) {
            auStack_334[0] = *(uint *)(param_2 + 400);
          }
          break;
        }
        puStack_348 = (uint *)0x0;
        iVar5 = ReadFile(*(undefined8 *)(param_2 + 0xe0));
        if (iVar5 == 0) {
code_r0x00018014c0e9:
          uStack_328 = CONCAT44(_UNK_1807c48bc,_UNK_1807c48b8);
          uStack_320 = CONCAT44(_UNK_1807c48c4,_UNK_1807c48c0);
          uVar2 = uStack_328;
          uVar3 = uStack_320;
code_r0x00018014c0f6:
          uStack_320 = uVar3;
          uStack_328 = uVar2;
          uVar4 = GetLastError();
          FUN_18014bb80(param_1,param_2,uVar4,&uStack_328);
          goto code_r0x00018014c10f;
        }
        if ((uStack_2d8 & 2) != 0) {
          puStack_348 = (uint *)0x0;
          iVar5 = ReadFile(*(undefined8 *)(param_2 + 0xe0),auStack_2c8,0x278);
          if (iVar5 == 0) goto code_r0x00018014c0e9;
          lVar6 = func_0x000180746094(0x274);
          *(longlong *)(param_2 + 0x1a0) = lVar6;
          if (lVar6 == 0) {
            FUN_180149034(0xe,&UNK_1807c4840);
          }
          func_0x000180746604(*(undefined8 *)(param_2 + 0x1a0));
          *(uint *)(param_2 + 0x1a8) = uStack_2d8 & 4;
        }
        if ((uStack_2d8 & 1) == 0) break;
        *(undefined8 *)(param_2 + 400) = uStack_2d0;
      }
      puVar7 = (undefined8 *)(**(code **)(param_2 + 0x48))(auStack_2e8,param_2,auStack_334[0]);
      puStack_348 = (uint *)0x0;
      uVar2 = *puVar7;
      uVar3 = puVar7[1];
      uStack_318._0_4_ = (uint)uVar2;
      uVar1 = (uint)uStack_318;
      uStack_318 = uVar2;
      uStack_310 = uVar3;
      iVar5 = ReadFile(*(undefined8 *)(param_2 + 0xe0),uVar3);
      if (iVar5 == 0) goto code_r0x00018014c0f6;
      if (*(int *)(param_2 + 0xd8) == 0) {
        uStack_328 = uVar2;
        uStack_320 = uVar3;
        (**(code **)(param_2 + 0x50))(param_2);
      }
      else {
        *(longlong *)(param_2 + 400) = *(longlong *)(param_2 + 400) - (ulonglong)uStack_338;
        if (*(code **)(param_2 + 0x58) == (code *)0x0) {
          if (*(code **)(param_2 + 0x50) != (code *)0x0) {
            uStack_2f8 = uVar2;
            uStack_2f0 = uVar3;
            (**(code **)(param_2 + 0x50))(param_2);
          }
        }
        else {
          uStack_308 = uVar2;
          uStack_300 = uVar3;
          (**(code **)(param_2 + 0x58))(param_2);
        }
        if (*(longlong *)(param_2 + 0x1a0) != 0) {
          func_0x00018074608e();
          *(undefined8 *)(param_2 + 0x1a0) = 0;
        }
      }
    } while (uVar1 < uStack_338);
code_r0x00018014c10f:
    if (((*(uint *)(param_2 + 0x38) & 0x100) != 0) && ((*(uint *)(param_2 + 0x38) & 0x20000) == 0))
    {
      FUN_18014bc44(param_1,param_2);
    }
  }
code_r0x00018014c128:
  uVar1 = *(uint *)(param_2 + 0x38);
  *(int *)(param_2 + 0x60) = *(int *)(param_2 + 0x60) + -1;
  if ((((uVar1 & 1) != 0) && (*(int *)(param_2 + 0x60) == 0)) && ((uVar1 & 4) == 0)) {
    *(uint *)(param_2 + 0x38) = uVar1 | 4;
    *(undefined8 *)(param_2 + 0x30) = *(undefined8 *)(param_1 + 0x58);
    *(longlong *)(param_1 + 0x58) = param_2;
  }
  FUN_180745b60(uStack_48 ^ (ulonglong)auStack_368);
  return;
}

