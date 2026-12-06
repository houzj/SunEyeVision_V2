
undefined8 FUN_180745600(longlong *param_1,int param_2,uint param_3)

{
  uint *puVar1;
  uint *puVar2;
  undefined8 *puVar3;
  undefined4 *puVar4;
  longlong lVar5;
  undefined4 uVar6;
  int iVar7;
  
  if (param_2 == 0) {
    if (param_3 < 0x80000000) {
      puVar2 = (uint *)calloc(1,0x18);
      if (puVar2 == (uint *)0x0) {
        uVar6 = 0xc;
      }
      else {
        *puVar2 = param_3;
        puVar1 = puVar2 + 2;
        iVar7 = 0;
        if (puVar1 != (uint *)0x0) {
          puVar3 = (undefined8 *)calloc(1,0x30);
          if (puVar3 == (undefined8 *)0x0) {
            puVar1[0] = 0;
            puVar1[1] = 0;
          }
          else {
            *puVar3 = 0;
            puVar3[5] = 0;
            *(undefined4 *)(puVar3 + 1) = 0;
            puVar3[2] = 0;
            lVar5 = CreateEventA(0,0,0,0);
            puVar3[4] = lVar5;
            if (lVar5 == 0) {
              iVar7 = 0x1c;
              free(puVar3);
              puVar3 = (undefined8 *)0x0;
            }
            *(undefined8 **)puVar1 = puVar3;
            if (iVar7 == 0) {
              lVar5 = CreateSemaphoreA(0,0,0x7fffffff,0);
              *(longlong *)(puVar2 + 4) = lVar5;
              if (lVar5 != 0) {
                *param_1 = (longlong)puVar2;
                return 0;
              }
              FUN_180741f20(puVar1);
            }
          }
        }
        uVar6 = 0x1c;
        free(puVar2);
      }
    }
    else {
      uVar6 = 0x16;
    }
  }
  else {
    uVar6 = 1;
  }
  puVar4 = (undefined4 *)_errno();
  *puVar4 = uVar6;
  return 0xffffffff;
}

