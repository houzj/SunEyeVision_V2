
int FUN_180742b50(undefined8 *param_1,longlong *param_2)

{
  undefined8 *puVar1;
  undefined8 *puVar2;
  undefined8 *puVar3;
  longlong lVar4;
  int iVar5;
  int iVar6;
  
  iVar5 = 0;
  if (param_1 == (undefined8 *)0x0) {
    return 0x16;
  }
  if ((param_2 == (longlong *)0x0) || (*param_2 == 0)) {
    puVar1 = (undefined8 *)calloc(1);
    if (puVar1 == (undefined8 *)0x0) {
      iVar5 = 0xc;
    }
    else {
      puVar1[3] = 0;
      *(undefined4 *)(puVar1 + 4) = 0;
      puVar2 = (undefined8 *)calloc(1);
      if (puVar2 == (undefined8 *)0x0) {
        iVar6 = 0xc;
      }
      else {
        *puVar2 = 0;
        puVar2[5] = 0;
        *(undefined4 *)(puVar2 + 1) = 0;
        puVar2[2] = 0;
        lVar4 = CreateEventA(0,0,0,0);
        puVar2[4] = lVar4;
        iVar6 = iVar5;
        if (lVar4 == 0) {
          iVar6 = 0x1c;
          free(puVar2);
          puVar2 = (undefined8 *)0x0;
        }
      }
      *puVar1 = puVar2;
      if (iVar6 == 0) {
        puVar2 = puVar1 + 1;
        if (puVar2 == (undefined8 *)0x0) {
          iVar6 = 0x16;
        }
        else {
          puVar3 = (undefined8 *)calloc(1);
          if (puVar3 == (undefined8 *)0x0) {
            iVar6 = 0xc;
          }
          else {
            *puVar3 = 0;
            puVar3[5] = 0;
            *(undefined4 *)(puVar3 + 1) = 0;
            puVar3[2] = 0;
            lVar4 = CreateEventA(0,0,0,0);
            puVar3[4] = lVar4;
            iVar6 = iVar5;
            if (lVar4 == 0) {
              iVar6 = 0x1c;
              free(puVar3);
              puVar3 = (undefined8 *)0x0;
            }
          }
          *puVar2 = puVar3;
          if (iVar6 == 0) {
            iVar6 = FUN_180741a70(puVar1 + 2,0);
            if (iVar6 == 0) {
              *(undefined4 *)((longlong)puVar1 + 0x24) = 0xfacade2;
              goto DAT_180742c44;
            }
            FUN_180741f20(puVar2);
          }
        }
        FUN_180741f20(puVar1);
      }
      iVar5 = iVar6;
      free(puVar1);
      puVar1 = (undefined8 *)0x0;
    }
  }
  else {
    iVar5 = 0x16;
    puVar1 = (undefined8 *)0x0;
  }
DAT_180742c44:
  *param_1 = puVar1;
  return iVar5;
}

