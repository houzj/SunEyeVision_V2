
ulonglong FUN_180012ff0(int param_1,undefined8 param_2,undefined4 param_3,undefined1 *param_4,
                       int param_5)

{
  uint uVar1;
  uint uVar2;
  ulonglong uVar3;
  longlong lVar4;
  undefined1 *puVar5;
  longlong lVar6;
  longlong lVar7;
  int iVar8;
  int iVar9;
  
  uVar3 = func_0x000180009a80(param_1);
  if ((int)uVar3 == 0) {
    lVar7 = (longlong)param_1 * 0x80;
    uVar1 = *(uint *)(lVar7 + 0x18085256c);
    lVar4 = func_0x000180746094(0xd0);
    puVar5 = (undefined1 *)func_0x000180746094(uVar1);
    if (lVar4 != 0) {
      if (puVar5 != (undefined1 *)0x0) {
        iVar9 = 0;
        while (param_5 != 0) {
          puVar5[3] = (char)iVar9;
          *puVar5 = (char)((uint)iVar9 >> 0x18);
          puVar5[1] = (char)((uint)iVar9 >> 0x10);
          iVar8 = iVar9 + 1;
          puVar5[2] = (char)((uint)iVar9 >> 8);
          uVar2 = (**(code **)(lVar7 + 0x1808525b8))(lVar4);
          uVar3 = (ulonglong)uVar2;
          if (uVar2 != 0) goto code_r0x00018001312b;
          uVar2 = (**(code **)(lVar7 + 0x1808525c0))(lVar4,param_2,param_3);
          uVar3 = (ulonglong)uVar2;
          if (uVar2 != 0) goto code_r0x00018001312b;
          uVar2 = (**(code **)(lVar7 + 0x1808525c0))(lVar4,puVar5,4);
          uVar3 = (ulonglong)uVar2;
          if (uVar2 != 0) goto code_r0x00018001312b;
          uVar2 = (**(code **)(lVar7 + 0x1808525c8))(lVar4);
          uVar3 = (ulonglong)uVar2;
          if (uVar2 != 0) goto code_r0x00018001312b;
          uVar2 = 0;
          iVar9 = iVar8;
          if (uVar1 != 0) {
            lVar6 = (longlong)puVar5 - (longlong)param_4;
            do {
              if (param_5 == 0) goto code_r0x000180013129;
              uVar2 = uVar2 + 1;
              param_5 = param_5 + -1;
              *param_4 = param_4[lVar6];
              param_4 = param_4 + 1;
            } while (uVar2 < uVar1);
          }
        }
code_r0x000180013129:
        uVar3 = 0;
code_r0x00018001312b:
        func_0x00018074608e(puVar5);
        func_0x00018074608e(lVar4);
        return uVar3;
      }
      func_0x00018074608e(lVar4);
    }
    if (puVar5 != (undefined1 *)0x0) {
      func_0x00018074608e(puVar5);
    }
    uVar3 = 0xd;
  }
  return uVar3;
}

