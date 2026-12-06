// rea decompile_all
// name: FUN_1800334e0
// address: 0x1800334e0
// body: available
// range: 0x1800334e0-0x180033780 inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB SMQComm.pdb (GUID 18c07ab4-b144-49e2-b05e-3060cbc643a7, age (hex) 1, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

void FUN_1800334e0(longlong param_1)

{
  longlong *plVar1;
  int *piVar2;
  char cVar3;
  int iVar4;
  undefined8 *puVar5;
  SOCKET s;
  longlong *plVar6;
  undefined8 *puVar7;
  longlong lVar8;
  undefined8 uVar9;
  longlong *plVar10;
  undefined1 auStack_88 [32];
  undefined4 local_68;
  SOCKET local_60;
  _FILETIME local_58;
  undefined8 local_50;
  undefined1 local_48 [8];
  undefined8 *local_40;
  ulonglong local_38;
  
  local_50 = 0xfffffffffffffffe;
  local_38 = DAT_18005c000 ^ (ulonglong)auStack_88;
  FUN_1800282a0(param_1 + 0x140);
  plVar10 = (longlong *)**(longlong **)(param_1 + 0x170);
  local_40 = plVar10;
  if (plVar10 != *(longlong **)(param_1 + 0x170)) {
    do {
      puVar5 = (undefined8 *)plVar10[5];
      if (puVar5 == (undefined8 *)0x0) {
LAB_180033725:
        plVar10 = (longlong *)FUN_180029030(param_1 + 0x170,local_48,plVar10);
        plVar10 = (longlong *)*plVar10;
        local_40 = plVar10;
      }
      else {
        GetSystemTimeAsFileTime(&local_58);
        if ((30000 < ((longlong)local_58 / 10 + -0x295e9648864000) - puVar5[0x1c]) &&
           (puVar5[0x20] == 0)) {
          s = puVar5[8];
          lVar8 = FUN_180002910();
          plVar6 = *(longlong **)(lVar8 + 0x10);
          lVar8 = *(longlong *)(lVar8 + 8);
          if (plVar6 != (longlong *)0x0) {
            LOCK();
            *(int *)(plVar6 + 1) = (int)plVar6[1] + 1;
            UNLOCK();
            plVar10 = local_40;
          }
          if (lVar8 == 0) {
            if (plVar6 != (longlong *)0x0) {
              LOCK();
              plVar1 = plVar6 + 1;
              *(int *)plVar1 = (int)*plVar1 + -1;
              UNLOCK();
              plVar10 = local_40;
              if ((int)*plVar1 == 0) {
                (**(code **)*plVar6)(plVar6);
                LOCK();
                piVar2 = (int *)((longlong)plVar6 + 0xc);
                *piVar2 = *piVar2 + -1;
                UNLOCK();
                plVar10 = local_40;
                if (*piVar2 == 0) {
                  (**(code **)(*plVar6 + 8))(plVar6);
                  plVar10 = local_40;
                }
              }
            }
          }
          else {
            iVar4 = *(int *)(lVar8 + 0x40);
            if (plVar6 != (longlong *)0x0) {
              LOCK();
              plVar10 = plVar6 + 1;
              *(int *)plVar10 = (int)*plVar10 + -1;
              UNLOCK();
              if ((int)*plVar10 == 0) {
                (**(code **)*plVar6)(plVar6);
                LOCK();
                piVar2 = (int *)((longlong)plVar6 + 0xc);
                *piVar2 = *piVar2 + -1;
                UNLOCK();
                if (*piVar2 == 0) {
                  (**(code **)(*plVar6 + 8))(plVar6);
                }
              }
            }
            plVar10 = local_40;
            if (iVar4 < 4) {
              uVar9 = FUN_180002910();
              local_68 = 0x274;
              local_60 = s;
              FUN_180002af0(uVar9,3,"[%s@%d] Find invalid socket, ConnSocketFd[%d]",
                            "CMQCommBaseServer::CheckInvalidSocketInfo");
              plVar10 = local_40;
            }
          }
          FUN_18002ba70(puVar5);
          local_40 = puVar5;
          FUN_18002ba70(puVar5);
          puVar5[7] = 0;
          puVar5[0xf] = 0;
          puVar5[9] = 0;
          if ((LPCRITICAL_SECTION)(puVar5 + 0x10) != (LPCRITICAL_SECTION)0x0) {
            DeleteCriticalSection((LPCRITICAL_SECTION)(puVar5 + 0x10));
          }
          if ((LPCRITICAL_SECTION)(puVar5 + 10) != (LPCRITICAL_SECTION)0x0) {
            DeleteCriticalSection((LPCRITICAL_SECTION)(puVar5 + 10));
          }
          operator_delete(puVar5);
          closesocket(s);
          goto LAB_180033725;
        }
        if (*(char *)((longlong)plVar10 + 0x19) == '\0') {
          puVar5 = (undefined8 *)plVar10[2];
          if (*(char *)((longlong)puVar5 + 0x19) == '\0') {
            cVar3 = *(char *)((longlong)*puVar5 + 0x19);
            plVar10 = puVar5;
            puVar5 = (undefined8 *)*puVar5;
            while (local_40 = plVar10, cVar3 == '\0') {
              cVar3 = *(char *)((longlong)*puVar5 + 0x19);
              plVar10 = puVar5;
              puVar5 = (undefined8 *)*puVar5;
            }
          }
          else {
            cVar3 = *(char *)(plVar10[1] + 0x19);
            puVar7 = (undefined8 *)plVar10[1];
            puVar5 = plVar10;
            while ((plVar10 = puVar7, local_40 = plVar10, cVar3 == '\0' &&
                   (puVar5 == (undefined8 *)plVar10[2]))) {
              cVar3 = *(char *)(plVar10[1] + 0x19);
              puVar7 = (undefined8 *)plVar10[1];
              puVar5 = plVar10;
            }
          }
        }
      }
    } while (plVar10 != *(undefined8 **)(param_1 + 0x170));
  }
  FUN_1800283f0(param_1 + 0x140);
  return;
}

