// rea decompile_all
// name: FUN_180033090
// address: 0x180033090
// body: available
// range: 0x180033090-0x180033208 inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Ghidra Listing reports a terminal call at 0x180033204 to 0x1800283f0 FUN_1800283f0 (external=false, thunk=false, hasNoReturn=false); fallthrough is excluded by Ghidra's flow model. The reason for the terminal flow is not established by this observation.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB SMQComm.pdb (GUID 18c07ab4-b144-49e2-b05e-3060cbc643a7, age (hex) 1, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


void FUN_180033090(longlong param_1,undefined8 param_2,undefined8 param_3,undefined8 param_4)

{
  char cVar1;
  void *pvVar2;
  SOCKET s;
  longlong *plVar3;
  longlong *plVar4;
  longlong *plVar5;
  longlong *plVar6;
  undefined8 uVar7;
  
  uVar7 = 0xfffffffffffffffe;
  FUN_1800282a0(param_1 + 0x140);
  plVar6 = (longlong *)(param_1 + 0x170);
  plVar5 = *(longlong **)*plVar6;
  if (plVar5 != (longlong *)*plVar6) {
    do {
      pvVar2 = (void *)plVar5[5];
      if (pvVar2 != (void *)0x0) {
        s = *(SOCKET *)((longlong)pvVar2 + 0x40);
        FUN_18002ba70(pvVar2);
        FUN_18002ba70(pvVar2);
        *(undefined8 *)((longlong)pvVar2 + 0x38) = 0;
        *(undefined8 *)((longlong)pvVar2 + 0x78) = 0;
        *(undefined8 *)((longlong)pvVar2 + 0x48) = 0;
        if ((LPCRITICAL_SECTION)((longlong)pvVar2 + 0x80) != (LPCRITICAL_SECTION)0x0) {
          DeleteCriticalSection((LPCRITICAL_SECTION)((longlong)pvVar2 + 0x80));
        }
        if ((LPCRITICAL_SECTION)((longlong)pvVar2 + 0x50) != (LPCRITICAL_SECTION)0x0) {
          DeleteCriticalSection((LPCRITICAL_SECTION)((longlong)pvVar2 + 0x50));
        }
        operator_delete(pvVar2);
        if (s != 0xffffffffffffffff) {
          closesocket(s);
        }
      }
      if (*(char *)((longlong)plVar5 + 0x19) == '\0') {
        plVar3 = (longlong *)plVar5[2];
        if (*(char *)((longlong)plVar3 + 0x19) == '\0') {
          cVar1 = *(char *)(*plVar3 + 0x19);
          plVar5 = plVar3;
          plVar3 = (longlong *)*plVar3;
          while (cVar1 == '\0') {
            cVar1 = *(char *)(*plVar3 + 0x19);
            plVar5 = plVar3;
            plVar3 = (longlong *)*plVar3;
          }
        }
        else {
          cVar1 = *(char *)(plVar5[1] + 0x19);
          plVar4 = (longlong *)plVar5[1];
          plVar3 = plVar5;
          while ((plVar5 = plVar4, cVar1 == '\0' && (plVar3 == (longlong *)plVar5[2]))) {
            cVar1 = *(char *)(plVar5[1] + 0x19);
            plVar4 = (longlong *)plVar5[1];
            plVar3 = plVar5;
          }
        }
      }
    } while (plVar5 != (longlong *)*plVar6);
  }
  cVar1 = *(char *)((longlong)*(longlong **)(*plVar6 + 8) + 0x19);
  plVar5 = *(longlong **)(*plVar6 + 8);
  while (cVar1 == '\0') {
    FUN_180029610(plVar6,plVar5[2],param_3,param_4,uVar7);
    plVar3 = (longlong *)*plVar5;
    operator_delete(plVar5);
    plVar5 = plVar3;
    cVar1 = *(char *)((longlong)plVar3 + 0x19);
  }
  *(longlong *)(*plVar6 + 8) = *plVar6;
  *(longlong *)*plVar6 = *plVar6;
  *(longlong *)(*plVar6 + 0x10) = *plVar6;
  *(undefined8 *)(param_1 + 0x178) = 0;
  FUN_1800283f0(param_1 + 0x140);
  return;
}

